using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3;

public class Id3Response
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("error_messages")]
    public string? Errors { get; set; }

    public bool IsFault() => Status == 1;
}
