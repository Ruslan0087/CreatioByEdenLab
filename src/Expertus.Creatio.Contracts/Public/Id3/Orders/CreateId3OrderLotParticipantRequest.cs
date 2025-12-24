using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Orders;

public record CreateId3OrderLotParticipantRequest
{
    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }
}
