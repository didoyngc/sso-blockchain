using Grpc.Net.Client;
using System.Security.Cryptography.X509Certificates;
public interface IHyperLedgerManager
{
    GrpcChannel NewGrpcConnection();
    // X509Certificate2 NewIdentity();
    Func<byte[], byte[]> NewSign();
    string ReadFirstFile(string dirPath);
    void ConnectToHyperLedgerNetwork();
}