using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Users;

public class UpdateId3UserRequest
{
    [JsonPropertyName("surname")]
    public string? Surname { get; set; }

    [JsonPropertyName("givenName")]
    public string? GivenName { get; set; }

    [JsonPropertyName("middleName")]
    public string? MiddleName { get; set; }

    [JsonPropertyName("birthDate")]
    public DateTime? BirthDate { get; set; }

    [JsonPropertyName("mobilePhone")]
    public string? MobilePhone { get; set; }

    [JsonPropertyName("mobilePhoneVerified")]
    public string? MobilePhoneVerified { get; set; }

    [JsonPropertyName("company")]
    public string? Company { get; set; }

    [JsonPropertyName("jobTitle")]
    public string? JobTitle { get; set; }

    [JsonPropertyName("jobCode")]
    public string? JobCode { get; set; }
}
