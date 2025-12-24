using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Users;

public class Id3ChangeUserEmailResponse
{
    [JsonPropertyName("link")]
    public string? Link { get; set; }

    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("error_messages")]
    public string? ErrorMessages { get; set; }
}
