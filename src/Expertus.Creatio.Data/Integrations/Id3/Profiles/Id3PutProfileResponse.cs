using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Profiles;

public class Id3PutProfileResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("isnew")]
    public int IsNew { get; set; }

    [JsonPropertyName("error_messages")]
    public string? ErrorMessages { get; set; }
}
