using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public class EsputnikSendPreparedEmailsResultResponse
{
    [JsonPropertyName("locator")]
    public required string Locator { get; set; }

    [JsonPropertyName("status")]
    public required string Status { get; set; }

    [JsonPropertyName("requestId")]
    public Guid? RequestId { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
