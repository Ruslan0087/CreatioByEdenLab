using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Users;

public class CreateId3UserRequest
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = null!;

    [JsonPropertyName("lastName")]
    public string LastName { get; set; } = null!;

    [JsonPropertyName("firstName")]
    public string FirstName { get; set; } = null!;

    [JsonPropertyName("middleName")]
    public string? MiddleName { get; set; }

    [JsonPropertyName("birthDate")]
    public string? BirthDate { get; set; }

    [JsonPropertyName("mobilePhone")]
    public string? MobilePhone { get; set; } = null!;

    [JsonPropertyName("company")]
    public string? Company { get; set; }

    [JsonPropertyName("job")]
    public string? JobCode { get; set; } = null!;
}
