#!/bin/bash

# Configuration
DIDEM_DIR=$(pwd)
FABRIC_SAMPLES_DIR="$(pwd)/../fabric-samples/test-network"

echo "=========================================================="
echo "    Hybrid SSO + Blockchain TOTP Initialization Script    "
echo "=========================================================="

# Check if fabric-samples exists
if [ ! -d "$FABRIC_SAMPLES_DIR" ]; then
    echo "[!] Error: fabric-samples/test-network not found at $FABRIC_SAMPLES_DIR"
    echo "    Please ensure fabric-samples is cloned in the parent directory."
    exit 1
fi

echo "[1/4] Starting Hyperledger Fabric Network..."
cd "$FABRIC_SAMPLES_DIR"
./network.sh down
./network.sh up createChannel -c mychannel -ca

echo ""
echo "[2/4] Deploying SSO Chaincode..."
# Note: we use absolute paths for the chaincode path just in case
./network.sh deployCC -ccn sso_smartcontract -ccp "$DIDEM_DIR/chaincode-go" -ccl go -cccg "$DIDEM_DIR/chaincode-go/collections_config.json"

if [ $? -ne 0 ]; then
    echo "[!] Chaincode deployment failed. Exiting."
    exit 1
fi

echo ""
echo "[3/4] Starting Go REST API Gateway in background..."
cd "$DIDEM_DIR/rest-api-go"
# Kill any existing Go REST API on port 3000
lsof -ti:3000 | xargs kill -9 2>/dev/null

# Build first to avoid 'go run' download delays on fresh environments
echo "      Building Go REST API..."
go build -o api main.go
./api > rest-api.log 2>&1 &
GO_PID=$!
echo "      Go REST API started with PID $GO_PID (logs in rest-api-go/rest-api.log)"

echo "      Waiting for port 3000 to become available..."
while ! nc -z localhost 3000; do
  sleep 1
done
echo "      Port 3000 is open! Proceeding to IdentityServer..."

echo ""
echo "[4/4] Starting .NET IdentityServer..."
cd "$DIDEM_DIR/IdentityServer/IdentityServer"
echo "      IdentityServer is launching in the foreground."
echo "      Press Ctrl+C to stop the IdentityServer."
echo "      (The Go REST API will continue running in the background)."
echo "=========================================================="
dotnet run

# Cleanup Go API when dotnet exits
kill -9 $GO_PID 2>/dev/null
echo "Shutdown complete."
