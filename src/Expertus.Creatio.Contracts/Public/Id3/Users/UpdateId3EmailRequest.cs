using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Users;

public class UpdateId3EmailRequest
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = default!;

    [JsonPropertyName("emailNew")]
    public string EmailNew { get; set; } = default!;

    [JsonPropertyName("emailChangeLink")]
    public string EmailChangeLink { get; set; } = default!;
}
