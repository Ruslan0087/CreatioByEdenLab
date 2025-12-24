using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Profiles;

public class Id3PutProfileRequest
{
    [JsonPropertyName("userID")]
    public string? UserId { get; set; }

    [JsonPropertyName("Email")]
    public string? Email { get; set; }

    [JsonPropertyName("lname")]
    public string? LastName { get; set; }

    [JsonPropertyName("fname")]
    public string? FirstName { get; set; }

    [JsonPropertyName("mname")]
    public string? MiddleName { get; set; }

    [JsonPropertyName("bday")]
    public string? Birthday { get; set; }

    [JsonPropertyName("company")]
    public string? Company { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("updateDate")]
    public string? UpdateDate { get; set; }

    [JsonPropertyName("jobTitle")]
    public string? JobTitle { get; set; }

    [JsonPropertyName("jobCode")]
    public string? JobCode { get; set; }

    [JsonPropertyName("contactId")]
    public required string ContactId { get; set; }
}
