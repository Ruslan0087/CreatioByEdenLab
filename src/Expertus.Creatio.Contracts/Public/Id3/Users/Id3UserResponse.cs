using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Users;

public class Id3UserResponse
{
    [JsonPropertyName("userId")]
    public string? UserId { get; set; }

    [JsonPropertyName("updateDate")]
    public string? UpdateDate { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("contactId")]
    public Guid ContactId { get; set; }
}
