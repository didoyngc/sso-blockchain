using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;
using Newtonsoft.Json;

public class HttpRequestService : IHttpRequestService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public HttpRequestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async void CreateUser(Asset user)
    {
        var requestUrl = "http://localhost:3000/invoke";
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("channelid", "mychannel"),
            new KeyValuePair<string, string>("chaincodeid", "sso_smartcontract"),
            new KeyValuePair<string, string>("function", "CreateAsset"),
            new KeyValuePair<string, string>("args", user.ID),
            new KeyValuePair<string, string>("args", "TEST"),
            new KeyValuePair<string, string>("args", "1"),
            new KeyValuePair<string, string>("args", user.Owner),
            new KeyValuePair<string, string>("args", "1"),
        });

        var response = await _httpClient.PostAsync(requestUrl, content);
        response.EnsureSuccessStatusCode();
    }

    public async void DeleteUser(string id)
    {
        var requestUrl = "http://localhost:3000/invoke";
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("channelid", "mychannel"),
            new KeyValuePair<string, string>("chaincodeid", "sso_smartcontract"),
            new KeyValuePair<string, string>("function", "DeleteAsset"),
            new KeyValuePair<string, string>("args", id)
        });

        var response = await _httpClient.PostAsync(requestUrl, content);
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<Asset>> GetAllAssetsAsync()
    {

        var requestUrl = "http://localhost:3000/query?channelid=mychannel&chaincodeid=sso_smartcontract&function=GetAllAssets";

        var response = await _httpClient.GetAsync(requestUrl);
        response.EnsureSuccessStatusCode();


        // var jsonResponse = await response.Content.ReadAsStringAsync();
        // var options = new JsonSerializerOptions
        // {
        //     PropertyNameCaseInsensitive = true
        // };

        // var assets = JsonSerializer.Deserialize<HyperLedgerResponse>(jsonResponse,options);
        // return assets.Response;

      var jsonResponse = await response.Content.ReadAsStringAsync();
      jsonResponse = jsonResponse.Substring(jsonResponse.IndexOf('['));
      var assets  = JsonConvert.DeserializeObject<List<Asset>>(jsonResponse);
      return assets;

    }

    public async Task<List<BlockchainUser>> GetAllSsoUsersAsync()
    {
        var response = await _httpClient.GetAsync("http://localhost:3000/api/users");
        response.EnsureSuccessStatusCode();

        var jsonResponse = await response.Content.ReadAsStringAsync();
        return System.Text.Json.JsonSerializer.Deserialize<List<BlockchainUser>>(jsonResponse, JsonOptions) ?? new List<BlockchainUser>();
    }

    public async Task<Asset> GetUserById(string id)
    {
      var requestUrl = $"http://localhost:3000/query?channelid=mychannel&chaincodeid=sso_smartcontract&function=ReadAsset&args={id}";
      var response = await _httpClient.GetAsync(requestUrl);
      response.EnsureSuccessStatusCode();

      var jsonResponse = await response.Content.ReadAsStringAsync();
      jsonResponse = jsonResponse.Substring(jsonResponse.IndexOf('{'));
      var assets  = JsonConvert.DeserializeObject<Asset>(jsonResponse);
      return assets;
    }

    public async Task<string> InitLedgerAsync()
    {
        var requestUrl = "http://localhost:3000/invoke";
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("channelid", "mychannel"),
            new KeyValuePair<string, string>("chaincodeid", "sso_smartcontract"),
            new KeyValuePair<string, string>("function", "SSOSmartContract:InitLedger")
        });

        var response = await _httpClient.PostAsync(requestUrl, content);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }

    public Task<SsoApiResponse> RegisterSsoUserAsync(string email, string totpSecret)
    {
        return PostSsoApiAsync("http://localhost:3000/api/register", new
        {
            email,
            totpSecret
        });
    }

    public Task<SsoApiResponse> VerifySsoTotpAsync(string email, string totpCode)
    {
        return PostSsoApiAsync("http://localhost:3000/api/verify", new
        {
            email,
            totpCode
        });
    }

    public Task<SsoApiResponse> RevokeSsoUserAsync(string email)
    {
        return PostSsoApiAsync("http://localhost:3000/api/revoke", new
        {
            email
        });
    }

    public async Task UpdateUser(Asset user)
    {
        var requestUrl = "http://localhost:3000/invoke";
        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("channelid", "mychannel"),
            new KeyValuePair<string, string>("chaincodeid", "sso_smartcontract"),
            new KeyValuePair<string, string>("function", "UpdateAsset"),
            new KeyValuePair<string, string>("args", user.ID),
            new KeyValuePair<string, string>("args", user.Color),
            new KeyValuePair<string, string>("args", user.Size.ToString()),
            new KeyValuePair<string, string>("args", user.Owner),
            new KeyValuePair<string, string>("args", user.AppraisedValue.ToString()),
        });

        var response = await _httpClient.PostAsync(requestUrl, content);
        response.EnsureSuccessStatusCode();

        // return await response.Content.ReadAsStringAsync();
    }

    private async Task<SsoApiResponse> PostSsoApiAsync(string requestUrl, object payload)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(payload, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        var response = await _httpClient.PostAsync(requestUrl, content);
        var jsonResponse = await response.Content.ReadAsStringAsync();

        var apiResponse = System.Text.Json.JsonSerializer.Deserialize<SsoApiResponse>(jsonResponse, JsonOptions)
            ?? new SsoApiResponse { Success = false, Error = "Empty response from Fabric REST API" };

        if (!response.IsSuccessStatusCode && string.IsNullOrWhiteSpace(apiResponse.Error))
        {
            apiResponse.Error = response.ReasonPhrase;
        }

        return apiResponse;
    }
}