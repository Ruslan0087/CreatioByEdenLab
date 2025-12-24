using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Users;

public class Id3UpdateUserDirectionResponse
{
    [JsonPropertyName("succses")]
    public bool? Success { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("errorCode")]
    public string? ErrorCode { get; set; }
}
