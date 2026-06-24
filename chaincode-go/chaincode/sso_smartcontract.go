package chaincode

import (
	"crypto/sha256"
	"encoding/hex"
	"encoding/json"
	"fmt"
	"strings"
	"time"

	"github.com/hyperledger/fabric-contract-api-go/v2/contractapi"
	"github.com/pquerna/otp"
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

// ReplayRecord tracks the last accepted TOTP timestep to prevent same-window replay
type ReplayRecord struct {
	HashedEmail      string `json:"hashedEmail"`
	LastAcceptedStep int64  `json:"lastAcceptedStep"`
	LastAcceptedAt   string `json:"lastAcceptedAt"`
}

const (
	maxFailedAttempts   = 5                // Lock account after 5 failed attempts
	lockoutDurationMins = 15               // Lock for 15 minutes
	totpPeriodSeconds   = 30               // Standard TOTP period
	totpSkew            = 1                // Allow one timestep of clock drift
	rateLimitCollection = "rateLimitData"  // PDC for rate limit records
	replayCollection    = "replayData"     // PDC for accepted TOTP timesteps
	totpCollection      = "totpSecretData" // PDC for TOTP secrets
	totpCodeKey         = "totp_code"      // Transient-data key for submitted TOTP codes
	totpSecretKey       = "totp_secret"    // Transient-data key for TOTP secrets
)

// hashEmail creates a SHA-256 hash of the email for pseudonymous on-chain storage

// getTxTimestamp safely retrieves the deterministic transaction timestamp
func getTxTimestamp(ctx contractapi.TransactionContextInterface) time.Time {
	txTime, err := ctx.GetStub().GetTxTimestamp()
	if err != nil {
		return time.Unix(0, 0).UTC()
	}
	return time.Unix(txTime.Seconds, int64(txTime.Nanos)).UTC()
}

// hashEmail creates a SHA-256 hash of the email for pseudonymous on-chain storage
func hashEmail(email string) string {
	h := sha256.New()
	h.Write([]byte(email))
	return hex.EncodeToString(h.Sum(nil))
}

func transientValue(ctx contractapi.TransactionContextInterface, key string, label string) (string, error) {
	transientData, err := ctx.GetStub().GetTransient()
	if err != nil {
		return "", fmt.Errorf("failed to read transient data: %v", err)
	}

	valueBytes, ok := transientData[key]
	if !ok || len(valueBytes) == 0 {
		return "", fmt.Errorf("missing transient %s", label)
	}

	value := strings.TrimSpace(string(valueBytes))
	if value == "" {
		return "", fmt.Errorf("empty transient %s", label)
	}
	return value, nil
}

func matchingTOTPStep(secret string, code string, now time.Time) (int64, bool, error) {
	opts := totp.ValidateOpts{
		Period:    totpPeriodSeconds,
		Skew:      0,
		Digits:    otp.DigitsSix,
		Algorithm: otp.AlgorithmSHA1,
	}

	currentStep := now.Unix() / int64(totpPeriodSeconds)
	for offset := int64(-totpSkew); offset <= int64(totpSkew); offset++ {
		step := currentStep + offset
		if step < 0 {
			continue
		}
		expected, err := totp.GenerateCodeCustom(secret, time.Unix(step*int64(totpPeriodSeconds), 0).UTC(), opts)
		if err != nil {
			return 0, false, err
		}
		if expected == code {
			return step, true, nil
		}
	}
	return 0, false, nil
}

// InitLedger adds a base set of users to the ledger
func (s *SSOSmartContract) InitLedger(ctx contractapi.TransactionContextInterface) error {
	emails := []string{"didem@mu.edu.tr", "testUser@mu.edu.tr"}

	for _, email := range emails {
		hashed := hashEmail(email)
		user := User{
			HashedEmail: hashed,
			CreatedAt:   getTxTimestamp(ctx).Format(time.RFC3339),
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

// RegisterUser registers a new user, reads the TOTP secret from transient data,
// stores the secret
// in a Private Data Collection, and records the public registration event on-chain.
// Returns the TOTP secret so it can be displayed to the user (e.g., as a QR code).
func (s *SSOSmartContract) RegisterUser(ctx contractapi.TransactionContextInterface, email string) (string, error) {
	hashed := hashEmail(email)

	// Check if user already exists on-chain
	userData, _ := ctx.GetStub().GetState(hashed)
	if userData != nil {
		return "", fmt.Errorf("user already registered")
	}

	secretBase32, err := transientValue(ctx, totpSecretKey, "TOTP secret")
	if err != nil {
		return "", err
	}

	now := getTxTimestamp(ctx).Format(time.RFC3339)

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
		TOTPSecret:   secretBase32,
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

	replay := ReplayRecord{
		HashedEmail:      hashed,
		LastAcceptedStep: -1,
		LastAcceptedAt:   "",
	}
	replayJSON, _ := json.Marshal(replay)
	err = ctx.GetStub().PutPrivateData(replayCollection, hashed, replayJSON)
	if err != nil {
		return "", fmt.Errorf("failed to initialize replay record: %v", err)
	}

	// Record registration event on the immutable ledger
	err = s.recordAuthEvent(ctx, hashed, "REGISTER", true)
	if err != nil {
		return "", fmt.Errorf("failed to record registration event: %v", err)
	}

	return secretBase32, nil
}

// VerifyTOTPCode validates a TOTP code for the given user.
// This is a TRANSACTION (not a query) — it writes an audit event to the ledger
// and updates the rate limit record, creating an immutable authentication trail.
func (s *SSOSmartContract) VerifyTOTPCode(ctx contractapi.TransactionContextInterface, email string) (bool, error) {
	hashed := hashEmail(email)
	code, err := transientValue(ctx, totpCodeKey, "TOTP code")
	if err != nil {
		return false, err
	}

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
			if getTxTimestamp(ctx).Before(lockedUntil) {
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

	// Validate the TOTP code against the deterministic transaction timestamp.
	now := getTxTimestamp(ctx)
	matchedStep, valid, err := matchingTOTPStep(userPrivate.TOTPSecret, code, now)
	if err != nil {
		return false, fmt.Errorf("failed to validate TOTP code: %v", err)
	}

	if !valid {
		// Increment failed attempt counter
		rateLimit.FailedAttempts++
		rateLimit.LastAttemptAt = getTxTimestamp(ctx).Format(time.RFC3339)

		if rateLimit.FailedAttempts >= maxFailedAttempts {
			lockUntil := getTxTimestamp(ctx).Add(time.Duration(lockoutDurationMins) * time.Minute)
			rateLimit.LockedUntil = lockUntil.Format(time.RFC3339)
		}

		rateLimitJSON, _ := json.Marshal(rateLimit)
		ctx.GetStub().PutPrivateData(rateLimitCollection, hashed, rateLimitJSON)

		// Record failed authentication event
		_ = s.recordAuthEvent(ctx, hashed, "TOTP_VERIFY", false)
		return false, fmt.Errorf("invalid TOTP code (%d/%d attempts)", rateLimit.FailedAttempts, maxFailedAttempts)
	}

	replayData, err := ctx.GetStub().GetPrivateData(replayCollection, hashed)
	if err != nil {
		return false, fmt.Errorf("failed to check replay state: %v", err)
	}
	var replay ReplayRecord
	if replayData != nil {
		json.Unmarshal(replayData, &replay)
	}
	if replay.LastAcceptedStep == matchedStep {
		_ = s.recordAuthEvent(ctx, hashed, "TOTP_VERIFY", false)
		return false, fmt.Errorf("TOTP code already used for this time step")
	}

	// Successful verification — reset rate limit
	rateLimit.FailedAttempts = 0
	rateLimit.LockedUntil = ""
	rateLimit.LastAttemptAt = now.Format(time.RFC3339)
	rateLimitJSON, _ := json.Marshal(rateLimit)
	ctx.GetStub().PutPrivateData(rateLimitCollection, hashed, rateLimitJSON)

	replay = ReplayRecord{
		HashedEmail:      hashed,
		LastAcceptedStep: matchedStep,
		LastAcceptedAt:   now.Format(time.RFC3339),
	}
	replayJSON, _ := json.Marshal(replay)
	ctx.GetStub().PutPrivateData(replayCollection, hashed, replayJSON)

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
	_ = ctx.GetStub().DelPrivateData(replayCollection, hashed)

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
		if user.HashedEmail != "" && user.CreatedAt != "" && user.Status != "" {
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
	now := getTxTimestamp(ctx)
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

	// Include the transaction ID to avoid overwriting events created in the same millisecond.
	eventKey := fmt.Sprintf("AUTH_%s_%s_%s", hashedEmail, now.Format("20060102150405.000"), ctx.GetStub().GetTxID())
	return ctx.GetStub().PutState(eventKey, eventJSON)
}
