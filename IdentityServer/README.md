

1) blockchain network ün ayağa kaldırıllıması , blockchain kodunun network e deploy edilmesi test-network klasörünün içinden çalıştırılacak kodlar

sudo ./network.sh down
sudo ./network.sh up
sudo ./network.sh createChannel -ca
sudo ./network.sh deployCC -ccn basic -ccp ../asset-transfer-basic/chaincode-go -ccl go
export PATH=${PWD}/../bin:$PATH
export FABRIC_CFG_PATH=$PWD/../config/
export CORE_PEER_TLS_ENABLED=true
export CORE_PEER_LOCALMSPID=Org1MSP
export CORE_PEER_TLS_ROOTCERT_FILE=${PWD}/organizations/peerOrganizations/org1.example.com/peers/peer0.org1.example.com/tls/ca.crt
export CORE_PEER_MSPCONFIGPATH=${PWD}/organizations/peerOrganizations/org1.example.com/users/Admin@org1.example.com/msp
export CORE_PEER_ADDRESS=localhost:7051
sudo chown -R $(whoami) ${PWD} 

2) rest-api-go Hyperledger ile IdentityServer arasında iletişimi sağlayan api
3) chaincode-go Fabric chaincode üzerinde asset ekleme okuma .. yani kullanıcı eposta ve token kaydedildiği kontrol yapıldığı uygulama
4) IdentityServer kullanıcı doğrulama yapıldığı uygulama
5) Toplantı client uygulama (birden fazla uygulama olabilir sadece bir uygulama ile test edildi)
