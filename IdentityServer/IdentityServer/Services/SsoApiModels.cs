using System.Text.Json.Serialization;

public class BlockchainUser
{
    [JsonPropertyName("hashedEmail")]
    public string? HashedEmail { get; set; }

    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }
}

public class SsoApiResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("transactionId")]
    public string? TransactionId { get; set; }

    [JsonPropertyName("response")]
    public string? Response { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}
