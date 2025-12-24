using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Licenses;

public class Id3UpdateLicenseRequest
{
    [JsonPropertyName("code")]
    public string? Number { get; set; }

    [JsonPropertyName("type_code")]
    public Guid? TypeId { get; set; }

    [JsonPropertyName("productID")]
    public string? ProductCode { get; set; }

    [JsonPropertyName("dateStart")]
    public string? StartDate { get; set; }

    [JsonPropertyName("dateEnd")]
    public string? EndDate { get; set; }

    [JsonPropertyName("status")]
    public Guid? StageId { get; set; }
}
