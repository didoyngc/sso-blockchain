package chaincode

import (
	"crypto/sha256"
	"encoding/hex"
	"encoding/json"
	"fmt"
	"time"

	"github.com/hyperledger/fabric-contract-api-go/v2/contractapi"
	"github.com/pquerna/otp/totp"
)

// SSOSmartContract provides functions for SSO-based authentication with TOTP
type SSOSmartContract struct {
	contractapi.Contract
}

// User describes the public (on-chain) user record with pseudonymous identifier
type User struct {
	HashedEmail string `json:"hashedEmail"` // SHA-256 hash of email for pseudonymity
	CreatedAt   string `json:"createdAt"`   // ISO-8601 timestamp of registration
	Status      string `json:"status"`      // "active", "revoked"
}

// UserPrivateData holds sensitive TOTP data stored in Private Data Collections
type UserPrivateData struct {
	HashedEmail  string `json:"hashedEmail"`
	TOTPSecret   string `json:"totpSecret"` // Base32-encoded TOTP secret
	RegisteredAt string `json:"registeredAt"`
}

// AuthEvent records an authentication attempt on the immutable ledger
type AuthEvent struct {
	HashedEmail string `json:"hashedEmail"`
	Timestamp   string `json:"timestamp"`
	Success     bool   `json:"success"`
	EventType   string `json:"eventType"` // "TOTP_VERIFY", "REGISTER", "REVOKE"
}

// RateLimitRecord tracks failed TOTP attempts for brute-force protection
type RateLimitRecord struct {
	HashedEmail    string `json:"hashedEmail"`
	FailedAttempts int    `json:"failedAttempts"`
	LastAttemptAt  string `json:"lastAttemptAt"`
	LockedUntil    string `json:"lockedUntil"` // Empty string if not locked
}

const (
	maxFailedAttempts   = 5                // Lock account after 5 failed attempts
	lockoutDurationMins = 15               // Lock for 15 minutes
	rateLimitCollection = "rateLimitData"  // PDC for rate limit records
	totpCollection      = "totpSecretData" // PDC for TOTP secrets
)

// hashEmail creates a SHA-256 hash of the email for pseudonymous on-chain storage
func hashEmail(email string) string {
	h := sha256.New()
	h.Write([]byte(email))
	return hex.EncodeToString(h.Sum(nil))
}

// InitLedger adds a base set of users to the ledger
func (s *SSOSmartContract) InitLedger(ctx contractapi.TransactionContextInterface) error {
	emails := []string{"didem@mu.edu.tr", "testUser@mu.edu.tr"}

	for _, email := range emails {
		hashed := hashEmail(email)
		user := User{
			HashedEmail: hashed,
			CreatedAt:   time.Now().UTC().Format(time.RFC3339),
			Status:      "active",
		}
		userJSON, err := json.Marshal(user)
		if err != nil {
			return err
		}
		err = ctx.GetStub().PutState(hashed, userJSON)
		if err != nil {
			return fmt.Errorf("failed to put to world state: %v", err)
		}
	}
	return nil
}

// RegisterUser registers a new user, generates a TOTP secret, stores the secret
// in a Private Data Collection, and records the public registration event on-chain.
// Returns the TOTP secret so it can be displayed to the user (e.g., as a QR code).
func (s *SSOSmartContract) RegisterUser(ctx contractapi.TransactionContextInterface, email string) (string, error) {
	hashed := hashEmail(email)

	// Check if user already exists on-chain
	userData, _ := ctx.GetStub().GetState(hashed)
	if userData != nil {
		return "", fmt.Errorf("user already registered")
	}

	// Generate a TOTP secret (RFC 6238 compliant)
	secret, err := totp.Generate(totp.GenerateOpts{
		Issuer:      "SSO-Blockchain-Auth",
		AccountName: email,
		Period:      30,
		Digits:      6,
	})
	if err != nil {
		return "", fmt.Errorf("failed to generate TOTP secret: %v", err)
	}

	now := time.Now().UTC().Format(time.RFC3339)

	// Store public user record on-chain (pseudonymous — no plaintext email)
	user := User{
		HashedEmail: hashed,
		CreatedAt:   now,
		Status:      "active",
	}
	userJSON, _ := json.Marshal(user)
	err = ctx.GetStub().PutState(hashed, userJSON)
	if err != nil {
		return "", fmt.Errorf("failed to save user record: %v", err)
	}

	// Store TOTP secret in Private Data Collection (restricted access)
	privateData := UserPrivateData{
		HashedEmail:  hashed,
		TOTPSecret:   secret.Secret(),
		RegisteredAt: now,
	}
	privateJSON, _ := json.Marshal(privateData)
	err = ctx.GetStub().PutPrivateData(totpCollection, hashed, privateJSON)
	if err != nil {
		return "", fmt.Errorf("failed to save TOTP secret in private data collection: %v", err)
	}

	// Initialize rate limit record in PDC
	rateLimit := RateLimitRecord{
		HashedEmail:    hashed,
		FailedAttempts: 0,
		LastAttemptAt:  "",
		LockedUntil:    "",
	}
	rateLimitJSON, _ := json.Marshal(rateLimit)
	err = ctx.GetStub().PutPrivateData(rateLimitCollection, hashed, rateLimitJSON)
	if err != nil {
		return "", fmt.Errorf("failed to initialize rate limit record: %v", err)
	}

	// Record registration event on the immutable ledger
	err = s.recordAuthEvent(ctx, hashed, "REGISTER", true)
	if err != nil {
		return "", fmt.Errorf("failed to record registration event: %v", err)
	}

	return secret.Secret(), nil
}

// VerifyTOTPCode validates a TOTP code for the given user.
// This is a TRANSACTION (not a query) — it writes an audit event to the ledger
// and updates the rate limit record, creating an immutable authentication trail.
func (s *SSOSmartContract) VerifyTOTPCode(ctx contractapi.TransactionContextInterface, email, code string) (bool, error) {
	hashed := hashEmail(email)

	// Check if user exists and is active
	userData, err := ctx.GetStub().GetState(hashed)
	if err != nil || userData == nil {
		return false, fmt.Errorf("user not found")
	}
	var user User
	json.Unmarshal(userData, &user)
	if user.Status != "active" {
		return false, fmt.Errorf("user account is revoked")
	}

	// Check rate limiting — is the account locked?
	rateLimitData, err := ctx.GetStub().GetPrivateData(rateLimitCollection, hashed)
	if err != nil {
		return false, fmt.Errorf("failed to check rate limit: %v", err)
	}
	var rateLimit RateLimitRecord
	if rateLimitData != nil {
		json.Unmarshal(rateLimitData, &rateLimit)
		if rateLimit.LockedUntil != "" {
			lockedUntil, _ := time.Parse(time.RFC3339, rateLimit.LockedUntil)
			if time.Now().UTC().Before(lockedUntil) {
				_ = s.recordAuthEvent(ctx, hashed, "TOTP_VERIFY", false)
				return false, fmt.Errorf("account locked due to too many failed attempts. Try again after %s", rateLimit.LockedUntil)
			}
			// Lock expired — reset
			rateLimit.FailedAttempts = 0
			rateLimit.LockedUntil = ""
		}
	}

	// Retrieve TOTP secret from Private Data Collection
	privateData, err := ctx.GetStub().GetPrivateData(totpCollection, hashed)
	if err != nil || privateData == nil {
		return false, fmt.Errorf("TOTP secret not found in private data collection")
	}
	var userPrivate UserPrivateData
	json.Unmarshal(privateData, &userPrivate)

	// Validate the TOTP code (allows ±1 time step for clock drift)
	valid := totp.Validate(code, userPrivate.TOTPSecret)

	if !valid {
		// Increment failed attempt counter
		rateLimit.FailedAttempts++
		rateLimit.LastAttemptAt = time.Now().UTC().Format(time.RFC3339)

		if rateLimit.FailedAttempts >= maxFailedAttempts {
			lockUntil := time.Now().UTC().Add(time.Duration(lockoutDurationMins) * time.Minute)
			rateLimit.LockedUntil = lockUntil.Format(time.RFC3339)
		}

		rateLimitJSON, _ := json.Marshal(rateLimit)
		ctx.GetStub().PutPrivateData(rateLimitCollection, hashed, rateLimitJSON)

		// Record failed authentication event
		_ = s.recordAuthEvent(ctx, hashed, "TOTP_VERIFY", false)
		return false, fmt.Errorf("invalid TOTP code (%d/%d attempts)", rateLimit.FailedAttempts, maxFailedAttempts)
	}

	// Successful verification — reset rate limit
	rateLimit.FailedAttempts = 0
	rateLimit.LockedUntil = ""
	rateLimit.LastAttemptAt = time.Now().UTC().Format(time.RFC3339)
	rateLimitJSON, _ := json.Marshal(rateLimit)
	ctx.GetStub().PutPrivateData(rateLimitCollection, hashed, rateLimitJSON)

	// Record successful authentication event on the immutable ledger
	_ = s.recordAuthEvent(ctx, hashed, "TOTP_VERIFY", true)

	return true, nil
}

// RevokeUser marks a user as revoked (logical deletion for GDPR compliance).
// The TOTP secret in the Private Data Collection can be purged via blockToLive.
func (s *SSOSmartContract) RevokeUser(ctx contractapi.TransactionContextInterface, email string) error {
	hashed := hashEmail(email)

	userData, err := ctx.GetStub().GetState(hashed)
	if err != nil || userData == nil {
		return fmt.Errorf("user not found")
	}

	var user User
	json.Unmarshal(userData, &user)
	user.Status = "revoked"

	userJSON, _ := json.Marshal(user)
	err = ctx.GetStub().PutState(hashed, userJSON)
	if err != nil {
		return fmt.Errorf("failed to update user status: %v", err)
	}

	// Delete TOTP secret from Private Data Collection
	err = ctx.GetStub().DelPrivateData(totpCollection, hashed)
	if err != nil {
		return fmt.Errorf("failed to delete TOTP secret: %v", err)
	}

	// Delete rate limit record
	_ = ctx.GetStub().DelPrivateData(rateLimitCollection, hashed)

	// Record revocation event
	_ = s.recordAuthEvent(ctx, hashed, "REVOKE", true)

	return nil
}

// GetAllUsers returns all user records from the public ledger
func (s *SSOSmartContract) GetAllUsers(ctx contractapi.TransactionContextInterface) ([]*User, error) {
	resultsIterator, err := ctx.GetStub().GetStateByRange("", "")
	if err != nil {
		return nil, err
	}
	defer resultsIterator.Close()

	var users []*User
	for resultsIterator.HasNext() {
		queryResponse, err := resultsIterator.Next()
		if err != nil {
			return nil, err
		}
		var user User
		err = json.Unmarshal(queryResponse.Value, &user)
		if err != nil {
			// Skip non-user entries (e.g., auth events)
			continue
		}
		if user.HashedEmail != "" {
			users = append(users, &user)
		}
	}
	return users, nil
}

// GetAuthHistory retrieves authentication events for a user from the ledger
func (s *SSOSmartContract) GetAuthHistory(ctx contractapi.TransactionContextInterface, email string) ([]*AuthEvent, error) {
	hashed := hashEmail(email)
	prefix := "AUTH_" + hashed

	resultsIterator, err := ctx.GetStub().GetStateByRange(prefix+"_0", prefix+"_z")
	if err != nil {
		return nil, fmt.Errorf("failed to query auth history: %v", err)
	}
	defer resultsIterator.Close()

	var events []*AuthEvent
	for resultsIterator.HasNext() {
		queryResponse, err := resultsIterator.Next()
		if err != nil {
			return nil, err
		}
		var event AuthEvent
		err = json.Unmarshal(queryResponse.Value, &event)
		if err != nil {
			continue
		}
		events = append(events, &event)
	}
	return events, nil
}

// recordAuthEvent writes an authentication event to the immutable ledger.
// This creates a tamper-evident audit trail of all authentication attempts.
func (s *SSOSmartContract) recordAuthEvent(ctx contractapi.TransactionContextInterface, hashedEmail, eventType string, success bool) error {
	now := time.Now().UTC()
	event := AuthEvent{
		HashedEmail: hashedEmail,
		Timestamp:   now.Format(time.RFC3339),
		Success:     success,
		EventType:   eventType,
	}
	eventJSON, err := json.Marshal(event)
	if err != nil {
		return err
	}

	// Use composite key: AUTH_{hashedEmail}_{timestamp} for ordered retrieval
	eventKey := fmt.Sprintf("AUTH_%s_%s", hashedEmail, now.Format("20060102150405.000"))
	return ctx.GetStub().PutState(eventKey, eventJSON)
}
