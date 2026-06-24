package chaincode_test

import (
	"crypto/sha256"
	"encoding/hex"
	"encoding/json"
	"fmt"
	"testing"
	"time"

	"github.com/hyperledger/fabric-protos-go-apiv2/ledger/queryresult"
	"github.com/hyperledger/fabric-samples/asset-transfer-basic/chaincode-go/chaincode"
	"github.com/hyperledger/fabric-samples/asset-transfer-basic/chaincode-go/chaincode/mocks"
	"github.com/pquerna/otp/totp"
	"github.com/stretchr/testify/require"
	"google.golang.org/protobuf/types/known/timestamppb"
)

func hashTestEmail(email string) string {
	h := sha256.New()
	h.Write([]byte(email))
	return hex.EncodeToString(h.Sum(nil))
}

func setTestTimestamp(stub *mocks.ChaincodeStub, t time.Time) {
	stub.GetTxTimestampReturns(timestamppb.New(t.UTC()), nil)
	stub.GetTxIDReturns(fmt.Sprintf("tx-%d", t.UnixNano()))
}

func setTransientSecret(stub *mocks.ChaincodeStub, secret string) {
	stub.GetTransientReturns(map[string][]byte{"totp_secret": []byte(secret)}, nil)
}

func setTransientCode(stub *mocks.ChaincodeStub, code string) {
	stub.GetTransientReturns(map[string][]byte{"totp_code": []byte(code)}, nil)
}

func TestSSOInitLedger(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	setTestTimestamp(chaincodeStub, time.Date(2024, 1, 1, 0, 0, 0, 0, time.UTC))

	ssoContract := chaincode.SSOSmartContract{}
	err := ssoContract.InitLedger(transactionContext)
	require.NoError(t, err)

	// Verify PutState was called for both users (with hashed emails)
	require.GreaterOrEqual(t, chaincodeStub.PutStateCallCount(), 2)

	// Verify first call uses hashed email of didem@mu.edu.tr
	key, _ := chaincodeStub.PutStateArgsForCall(0)
	expectedHash := hashTestEmail("didem@mu.edu.tr")
	require.Equal(t, expectedHash, key)

	// Test error handling
	chaincodeStub.PutStateReturns(fmt.Errorf("failed inserting key"))
	err = ssoContract.InitLedger(transactionContext)
	require.EqualError(t, err, "failed to put to world state: failed inserting key")
}

func TestSSORegisterUser(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	setTestTimestamp(chaincodeStub, time.Date(2024, 1, 1, 0, 0, 0, 0, time.UTC))

	ssoContract := chaincode.SSOSmartContract{}

	// Test successful registration
	chaincodeStub.GetStateReturns(nil, nil) // User does not exist
	setTransientSecret(chaincodeStub, "JBSWY3DPEHPK3PXP")
	secret, err := ssoContract.RegisterUser(transactionContext, "newuser@example.com")
	require.NoError(t, err)
	require.Equal(t, "JBSWY3DPEHPK3PXP", secret)

	// Verify PutState was called (public user record + auth event)
	require.GreaterOrEqual(t, chaincodeStub.PutStateCallCount(), 1)

	// Verify PutPrivateData was called for TOTP secret, rate limit, and replay state
	require.GreaterOrEqual(t, chaincodeStub.PutPrivateDataCallCount(), 3)

	// Verify the first PutPrivateData call uses the TOTP collection
	collection, key, _ := chaincodeStub.PutPrivateDataArgsForCall(0)
	require.Equal(t, "totpSecretData", collection)
	expectedHash := hashTestEmail("newuser@example.com")
	require.Equal(t, expectedHash, key)

	// Test duplicate registration
	chaincodeStub.GetStateReturns([]byte("existing"), nil)
	_, err = ssoContract.RegisterUser(transactionContext, "existing@example.com")
	require.EqualError(t, err, "user already registered")
}

func TestSSORegisterUserRequiresTransientSecret(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	setTestTimestamp(chaincodeStub, time.Date(2024, 1, 1, 0, 0, 0, 0, time.UTC))
	chaincodeStub.GetStateReturns(nil, nil)
	chaincodeStub.GetTransientReturns(map[string][]byte{}, nil)

	ssoContract := chaincode.SSOSmartContract{}
	_, err := ssoContract.RegisterUser(transactionContext, "missing-secret@example.com")
	require.EqualError(t, err, "missing transient TOTP secret")
}

func TestSSORegisterUserPseudonymity(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	setTestTimestamp(chaincodeStub, time.Date(2024, 1, 1, 0, 0, 0, 0, time.UTC))

	ssoContract := chaincode.SSOSmartContract{}
	chaincodeStub.GetStateReturns(nil, nil)
	setTransientSecret(chaincodeStub, "JBSWY3DPEHPK3PXP")

	_, err := ssoContract.RegisterUser(transactionContext, "test@example.com")
	require.NoError(t, err)

	// Verify that the on-chain key is the hash, not the email
	key, value := chaincodeStub.PutStateArgsForCall(0)
	expectedHash := hashTestEmail("test@example.com")
	require.Equal(t, expectedHash, key)

	// Verify the stored value does NOT contain the plaintext email
	require.NotContains(t, string(value), "test@example.com")

	// Verify it contains the hashed email
	require.Contains(t, string(value), expectedHash)
}

func TestSSOVerifyTOTPCode_Success(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	verifyTime := time.Date(2024, 1, 1, 0, 0, 45, 0, time.UTC)
	setTestTimestamp(chaincodeStub, verifyTime)

	email := "testverify@example.com"
	hashed := hashTestEmail(email)

	// Set up an active user on-chain
	user := chaincode.User{HashedEmail: hashed, Status: "active", CreatedAt: "2024-01-01T00:00:00Z"}
	userJSON, _ := json.Marshal(user)
	chaincodeStub.GetStateReturns(userJSON, nil)

	// Generate a real TOTP secret for testing
	secret, err := totp.Generate(totp.GenerateOpts{
		Issuer:      "SSO-Test",
		AccountName: email,
	})
	require.NoError(t, err)

	// Store the secret in the mock private data
	privateData := chaincode.UserPrivateData{
		HashedEmail: hashed,
		TOTPSecret:  secret.Secret(),
	}
	privateJSON, _ := json.Marshal(privateData)

	// Mock: GetPrivateData returns rate limit first (nil = no record), then TOTP secret
	chaincodeStub.GetPrivateDataReturnsOnCall(0, nil, nil)         // rate limit
	chaincodeStub.GetPrivateDataReturnsOnCall(1, privateJSON, nil) // TOTP secret
	chaincodeStub.GetPrivateDataReturnsOnCall(2, nil, nil)         // replay state

	// Generate a valid TOTP code
	code, err := totp.GenerateCode(secret.Secret(), verifyTime)
	require.NoError(t, err)
	setTransientCode(chaincodeStub, code)

	ssoContract := chaincode.SSOSmartContract{}
	valid, err := ssoContract.VerifyTOTPCode(transactionContext, email)
	require.NoError(t, err)
	require.True(t, valid)

	// Verify that an auth event was recorded (PutState called for the event)
	require.GreaterOrEqual(t, chaincodeStub.PutStateCallCount(), 1)
	require.GreaterOrEqual(t, chaincodeStub.PutPrivateDataCallCount(), 2)
}

func TestSSOVerifyTOTPCode_ReplayRejected(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	verifyTime := time.Date(2024, 1, 1, 0, 0, 45, 0, time.UTC)
	setTestTimestamp(chaincodeStub, verifyTime)

	email := "replay@example.com"
	hashed := hashTestEmail(email)

	user := chaincode.User{HashedEmail: hashed, Status: "active", CreatedAt: "2024-01-01T00:00:00Z"}
	userJSON, _ := json.Marshal(user)
	chaincodeStub.GetStateReturns(userJSON, nil)

	secret, err := totp.Generate(totp.GenerateOpts{
		Issuer:      "SSO-Test",
		AccountName: email,
	})
	require.NoError(t, err)

	privateData := chaincode.UserPrivateData{HashedEmail: hashed, TOTPSecret: secret.Secret()}
	privateJSON, _ := json.Marshal(privateData)
	replay := chaincode.ReplayRecord{
		HashedEmail:      hashed,
		LastAcceptedStep: verifyTime.Unix() / 30,
		LastAcceptedAt:   verifyTime.Format(time.RFC3339),
	}
	replayJSON, _ := json.Marshal(replay)

	chaincodeStub.GetPrivateDataReturnsOnCall(0, nil, nil)         // rate limit
	chaincodeStub.GetPrivateDataReturnsOnCall(1, privateJSON, nil) // TOTP secret
	chaincodeStub.GetPrivateDataReturnsOnCall(2, replayJSON, nil)  // replay state

	code, err := totp.GenerateCode(secret.Secret(), verifyTime)
	require.NoError(t, err)
	setTransientCode(chaincodeStub, code)

	ssoContract := chaincode.SSOSmartContract{}
	valid, err := ssoContract.VerifyTOTPCode(transactionContext, email)
	require.Error(t, err)
	require.False(t, valid)
	require.Contains(t, err.Error(), "already used")
}

func TestSSOVerifyTOTPCode_InvalidCode(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	setTestTimestamp(chaincodeStub, time.Date(2024, 1, 1, 0, 0, 45, 0, time.UTC))

	email := "testfail@example.com"
	hashed := hashTestEmail(email)

	// Set up an active user
	user := chaincode.User{HashedEmail: hashed, Status: "active", CreatedAt: "2024-01-01T00:00:00Z"}
	userJSON, _ := json.Marshal(user)
	chaincodeStub.GetStateReturns(userJSON, nil)

	// Store a TOTP secret
	privateData := chaincode.UserPrivateData{
		HashedEmail: hashed,
		TOTPSecret:  "JBSWY3DPEHPK3PXP", // Known test secret
	}
	privateJSON, _ := json.Marshal(privateData)

	chaincodeStub.GetPrivateDataReturnsOnCall(0, nil, nil)         // rate limit (empty)
	chaincodeStub.GetPrivateDataReturnsOnCall(1, privateJSON, nil) // TOTP secret

	setTransientCode(chaincodeStub, "000000")
	ssoContract := chaincode.SSOSmartContract{}
	valid, err := ssoContract.VerifyTOTPCode(transactionContext, email) // Wrong code
	require.Error(t, err)
	require.False(t, valid)
	require.Contains(t, err.Error(), "invalid TOTP code")
	require.Contains(t, err.Error(), "1/5 attempts") // First failed attempt
}

func TestSSOVerifyTOTPCode_RateLimiting(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	setTestTimestamp(chaincodeStub, time.Date(2024, 1, 1, 0, 0, 45, 0, time.UTC))

	email := "ratelimit@example.com"
	hashed := hashTestEmail(email)

	user := chaincode.User{HashedEmail: hashed, Status: "active", CreatedAt: "2024-01-01T00:00:00Z"}
	userJSON, _ := json.Marshal(user)
	chaincodeStub.GetStateReturns(userJSON, nil)

	// Simulate an account that is locked (LockedUntil is in the future)
	rateLimit := chaincode.RateLimitRecord{
		HashedEmail:    hashed,
		FailedAttempts: 5,
		LockedUntil:    "2099-12-31T23:59:59Z", // Far future = still locked
	}
	rateLimitJSON, _ := json.Marshal(rateLimit)

	chaincodeStub.GetPrivateDataReturnsOnCall(0, rateLimitJSON, nil) // rate limit

	setTransientCode(chaincodeStub, "123456")
	ssoContract := chaincode.SSOSmartContract{}
	valid, err := ssoContract.VerifyTOTPCode(transactionContext, email)
	require.Error(t, err)
	require.False(t, valid)
	require.Contains(t, err.Error(), "account locked")
}

func TestSSOVerifyTOTPCode_RevokedUser(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	setTestTimestamp(chaincodeStub, time.Date(2024, 1, 1, 0, 0, 45, 0, time.UTC))

	email := "revoked@example.com"
	hashed := hashTestEmail(email)

	// User is revoked
	user := chaincode.User{HashedEmail: hashed, Status: "revoked", CreatedAt: "2024-01-01T00:00:00Z"}
	userJSON, _ := json.Marshal(user)
	chaincodeStub.GetStateReturns(userJSON, nil)

	setTransientCode(chaincodeStub, "123456")
	ssoContract := chaincode.SSOSmartContract{}
	valid, err := ssoContract.VerifyTOTPCode(transactionContext, email)
	require.Error(t, err)
	require.False(t, valid)
	require.Contains(t, err.Error(), "revoked")
}

func TestSSORevokeUser(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	setTestTimestamp(chaincodeStub, time.Date(2024, 1, 1, 0, 0, 0, 0, time.UTC))

	email := "torevoke@example.com"
	hashed := hashTestEmail(email)

	user := chaincode.User{HashedEmail: hashed, Status: "active", CreatedAt: "2024-01-01T00:00:00Z"}
	userJSON, _ := json.Marshal(user)
	chaincodeStub.GetStateReturns(userJSON, nil)

	ssoContract := chaincode.SSOSmartContract{}
	err := ssoContract.RevokeUser(transactionContext, email)
	require.NoError(t, err)

	// Verify the user status was updated to "revoked"
	require.GreaterOrEqual(t, chaincodeStub.PutStateCallCount(), 1)

	// Verify TOTP, rate-limit, and replay private records were deleted
	require.GreaterOrEqual(t, chaincodeStub.DelPrivateDataCallCount(), 3)
	collection, key := chaincodeStub.DelPrivateDataArgsForCall(0)
	require.Equal(t, "totpSecretData", collection)
	require.Equal(t, hashed, key)
}

func TestSSORevokeUser_NotFound(t *testing.T) {
	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)

	chaincodeStub.GetStateReturns(nil, nil)

	ssoContract := chaincode.SSOSmartContract{}
	err := ssoContract.RevokeUser(transactionContext, "nonexistent@example.com")
	require.EqualError(t, err, "user not found")
}

func TestSSOGetAllUsers(t *testing.T) {
	user := &chaincode.User{HashedEmail: "abc123", Status: "active", CreatedAt: "2024-01-01T00:00:00Z"}
	bytes, err := json.Marshal(user)
	require.NoError(t, err)
	event := &chaincode.AuthEvent{HashedEmail: "event123", Success: true, EventType: "TOTP_VERIFY", Timestamp: "2024-01-01T00:00:00Z"}
	eventBytes, err := json.Marshal(event)
	require.NoError(t, err)

	iterator := &mocks.StateQueryIterator{}
	iterator.HasNextReturnsOnCall(0, true)
	iterator.HasNextReturnsOnCall(1, true)
	iterator.HasNextReturnsOnCall(2, false)
	iterator.NextReturnsOnCall(0, &queryresult.KV{Value: bytes}, nil)
	iterator.NextReturnsOnCall(1, &queryresult.KV{Value: eventBytes}, nil)

	chaincodeStub := &mocks.ChaincodeStub{}
	transactionContext := &mocks.TransactionContext{}
	transactionContext.GetStubReturns(chaincodeStub)
	chaincodeStub.GetStateByRangeReturns(iterator, nil)

	ssoContract := &chaincode.SSOSmartContract{}
	users, err := ssoContract.GetAllUsers(transactionContext)
	require.NoError(t, err)
	require.Len(t, users, 1)
	require.Equal(t, "abc123", users[0].HashedEmail)
	require.Equal(t, "active", users[0].Status)
}

func TestHashEmailDeterminism(t *testing.T) {
	// Same email should always produce the same hash
	hash1 := hashTestEmail("test@example.com")
	hash2 := hashTestEmail("test@example.com")
	require.Equal(t, hash1, hash2)

	// Different emails should produce different hashes
	hash3 := hashTestEmail("other@example.com")
	require.NotEqual(t, hash1, hash3)

	// Hash should be 64 hex characters (256 bits)
	require.Len(t, hash1, 64)
}
