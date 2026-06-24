import re

path = '/Users/asimsinanyuksel/Desktop/Didem/chaincode-go/chaincode/sso_smartcontract.go'
with open(path, 'r') as f:
    code = f.read()

# 1. Add getTxTimestamp helper
helper = """
// getTxTimestamp safely retrieves the deterministic transaction timestamp
func getTxTimestamp(ctx contractapi.TransactionContextInterface) time.Time {
	txTime, err := ctx.GetStub().GetTxTimestamp()
	if err != nil {
		return time.Unix(0, 0).UTC()
	}
	return time.Unix(txTime.Seconds, int64(txTime.Nanos)).UTC()
}
"""
code = code.replace('func hashEmail(email string) string {', helper + '\n// hashEmail creates a SHA-256 hash of the email for pseudonymous on-chain storage\nfunc hashEmail(email string) string {')

# 2. Replace time.Now().UTC()
code = code.replace('time.Now().UTC()', 'getTxTimestamp(ctx)')

# 3. Change RegisterUser signature and logic
old_register = """func (s *SSOSmartContract) RegisterUser(ctx contractapi.TransactionContextInterface, email string) (string, error) {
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

	now := getTxTimestamp(ctx).Format(time.RFC3339)"""

new_register = """func (s *SSOSmartContract) RegisterUser(ctx contractapi.TransactionContextInterface, email string, secretBase32 string) (string, error) {
	hashed := hashEmail(email)

	// Check if user already exists on-chain
	userData, _ := ctx.GetStub().GetState(hashed)
	if userData != nil {
		return "", fmt.Errorf("user already registered")
	}

	now := getTxTimestamp(ctx).Format(time.RFC3339)"""

code = code.replace(old_register, new_register)
code = code.replace('TOTPSecret:   secret.Secret(),', 'TOTPSecret:   secretBase32,')
code = code.replace('return secret.Secret(), nil', 'return secretBase32, nil')

with open(path, 'w') as f:
    f.write(code)

print("Chaincode fixed successfully.")
