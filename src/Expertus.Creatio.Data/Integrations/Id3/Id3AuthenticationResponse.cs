using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3;

public class Id3AuthenticationResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("token")]
    public string Token { get; set; } = null!;

    [JsonPropertyName("error_messages")]
    public string? ErrorMessages { get; set; }
}
