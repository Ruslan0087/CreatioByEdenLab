using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Autologin;

public class Id3AutoLoginSendIdResponse
{
    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("code")]
    public string Code { get; set; } = null!;
}
