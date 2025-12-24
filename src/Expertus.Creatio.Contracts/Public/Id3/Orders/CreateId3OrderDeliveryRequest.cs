using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Orders;

public record CreateId3OrderDeliveryRequest
{
    [JsonPropertyName("area")]
    public string? Area { get; set; }

    [JsonPropertyName("city")]
    public string? City { get; set; }

    [JsonPropertyName("region")]
    public string? Region { get; set; }

    [JsonPropertyName("street")]
    public string? Street { get; set; }

    [JsonPropertyName("house")]
    public string? House { get; set; }

    [JsonPropertyName("appt")]
    public string? Apartment { get; set; }

    [JsonPropertyName("box")]
    public string? Box { get; set; }

    [JsonPropertyName("postcode")]
    public string? Postcode { get; set; }

    [JsonPropertyName("orgName")]
    public string? OrganizationName { get; set; }
}
