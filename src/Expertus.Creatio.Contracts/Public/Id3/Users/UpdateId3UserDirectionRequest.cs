using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Users;

public class UpdateId3UserDirectionRequest
{
    [JsonPropertyName("directionId")]
    public Guid? DirectionId { get; set; }

    [JsonPropertyName("isSubscribed")]
    public bool IsSubscribed { get; set; }
}
