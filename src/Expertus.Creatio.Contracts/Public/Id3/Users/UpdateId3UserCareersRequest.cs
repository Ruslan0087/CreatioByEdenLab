using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Users;

public class UpdateId3UserCareersRequest
{
    [JsonPropertyName("edpou")]
    public string Edpou { get; set; } = default!;

    [JsonPropertyName("company")]
    public string Company { get; set; } = default!;

    [JsonPropertyName("actual")]
    public bool Actual { get; set; }
}
