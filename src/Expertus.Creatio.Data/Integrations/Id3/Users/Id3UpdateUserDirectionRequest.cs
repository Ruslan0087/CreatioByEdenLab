using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Users;

public class Id3UpdateUserDirectionRequest
{
    [JsonPropertyName("directionId")]
    public Guid? DirectionId { get; set; }

    [JsonPropertyName("isSubscribed")]
    public bool IsSubscribedToEmailNewsletter { get; set; }
}
