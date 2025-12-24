using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Licenses;

public class Id3LicenseLinkRequest
{
    [JsonPropertyName("productID")]
    public string? ProductId { get; set; }

    [JsonPropertyName("userID")]
    public string? UserId { get; set; }
}
