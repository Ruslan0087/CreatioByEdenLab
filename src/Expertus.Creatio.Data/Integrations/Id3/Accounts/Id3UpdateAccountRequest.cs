using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Accounts;

public class Id3UpdateAccountRequest
{
    [JsonPropertyName("fullNameYouControl")]
    public required string FullName { get; set; }
}
