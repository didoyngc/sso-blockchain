public interface IHttpRequestService
{
    void CreateUser(Asset user);
    void DeleteUser(string id);
    Task<List<Asset>> GetAllAssetsAsync();
    Task<Asset> GetUserById(string id);
    Task<List<BlockchainUser>> GetAllSsoUsersAsync();
    Task<string> InitLedgerAsync();
    Task<SsoApiResponse> RegisterSsoUserAsync(string email, string totpSecret);
    Task<SsoApiResponse> RevokeSsoUserAsync(string email);
    Task UpdateUser(Asset user);
    Task<SsoApiResponse> VerifySsoTotpAsync(string email, string totpCode);
}