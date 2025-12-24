using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Users;

public class Id3UpdateUserCareerRequest
{
    [JsonPropertyName("edpou")]
    public string Edpou { get; set; } = null!;

    [JsonPropertyName("company")]
    public string Company { get; set; } = null!;

    [JsonPropertyName("actual")]
    public bool IsActual { get; set; }
}
