using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Licenses;

public class Id3LicenseLinkResponse : Id3Response
{
    [JsonPropertyName("link")]
    public string Link { get; set; } = null!;
}
