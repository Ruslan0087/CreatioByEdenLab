using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Users;

public class Id3ChangeUserEmailRequest
{
    [JsonPropertyName("userID")]
    public string UserId { get; set; } = null!;

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("emailNew")]
    public string? NewEmail { get; set; }
}
