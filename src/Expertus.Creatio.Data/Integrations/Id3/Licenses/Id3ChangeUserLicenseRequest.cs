using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Licenses;

public class Id3ChangeUserLicenseRequest
{
    [JsonPropertyName("code")]
    public string LicenseNumber { get; set; } = null!;

    [JsonPropertyName("userID")]
    public string UserId { get; set; } = null!;
}
