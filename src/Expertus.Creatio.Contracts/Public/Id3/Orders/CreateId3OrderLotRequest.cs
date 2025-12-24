using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Orders;

public record CreateId3OrderLotRequest
{
    [JsonPropertyName("lotId")]
    public string? Id { get; set; }

    [JsonPropertyName("startDate")]
    public string? StartDate { get; set; }

    [JsonPropertyName("participant")]
    public CreateId3OrderLotParticipantRequest? Participant { get; set; }
}
