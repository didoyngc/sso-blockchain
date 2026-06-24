using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Grpc.Core;
using Grpc.Net.Client;




public class HyperLedgerManager : IHyperLedgerManager
{
    private const string MspID = "Org1MSP";
    private const string CryptoPath = "../../test-network/organizations/peerOrganizations/org1.example.com";
    private const string CertPath = CryptoPath + "/users/User1@org1.example.com/msp/signcerts";
    private const string KeyPath = CryptoPath + "/users/User1@org1.example.com/msp/keystore";
    private const string TlsCertPath = CryptoPath + "/peers/peer0.org1.example.com/tls/ca.crt";
    private const string PeerEndpoint = "dns:///127.0.0.1:7051";
    private const string GatewayPeer = "peer0.org1.example.com";



    public void ConnectToHyperLedgerNetwork()
    {
        var clientConnection = NewGrpcConnection();
        // var id = NewIdentity();
        var sign = NewSign();

        // using var gateway = Gateway.Builder()
        //     .Identity(id)
        //     .Sign(sign)
        //     .Connection(clientConnection)
        //     .EvaluateTimeout(TimeSpan.FromSeconds(5))
        //     .EndorseTimeout(TimeSpan.FromSeconds(15))
        //     .SubmitTimeout(TimeSpan.FromSeconds(5))
        //     .CommitStatusTimeout(TimeSpan.FromMinutes(1))
        //     .Build();

    }

    public GrpcChannel NewGrpcConnection()
    {
        var certificate = new X509Certificate2(File.ReadAllBytes(TlsCertPath));
        var credentials = new SslCredentials(File.ReadAllText(TlsCertPath));

        var channel = GrpcChannel.ForAddress(PeerEndpoint, new GrpcChannelOptions
        {
            // Credentials = ChannelCredentials.Create(new SslCredentials(certificate.Export(X509ContentType.Cert)))
        });

        return channel;
    }

    // public X509Identity NewIdentity()
    // {
    //     var certificatePem = ReadFirstFile(CertPath);
    //     var certificate = X509Certificate2.CreateFromPem(certificatePem, string.Empty);

    //     return new X509Identity(MspID, certificate);
    // }

    public Func<byte[], byte[]> NewSign()
    {
        var privateKeyPem = ReadFirstFile(KeyPath);
        var privateKey = RSA.Create();
        privateKey.ImportFromPem(privateKeyPem);

        return message =>
        {
            var signature = privateKey.SignData(message, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            return signature;
        };
    }

    public string ReadFirstFile(string dirPath)
    {
                var fileNames = Directory.GetFiles(dirPath);
        if (fileNames.Length == 0)
        {
            throw new FileNotFoundException("No files found in directory", dirPath);
        }

        return File.ReadAllText(fileNames[0]);
    }
}