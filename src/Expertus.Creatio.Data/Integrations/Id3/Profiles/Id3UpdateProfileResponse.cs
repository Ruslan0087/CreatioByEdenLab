using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Profiles;

public class Id3UpdateProfileResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("error_messages")]
    public string? ErrorMessages { get; set; }
}
