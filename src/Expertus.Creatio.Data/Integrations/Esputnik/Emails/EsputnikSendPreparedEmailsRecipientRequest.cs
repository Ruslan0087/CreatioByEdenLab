using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public class EsputnikSendPreparedEmailsRecipientRequest
{
    [JsonPropertyName("externalCustomerId")]
    public string? ExternalCustomerId { get; set; }

    [JsonPropertyName("externalRequestId")]
    public string? ExternalRequestId { get; set; }

    [JsonPropertyName("locator")]
    public string? Locator { get; set; }
}
