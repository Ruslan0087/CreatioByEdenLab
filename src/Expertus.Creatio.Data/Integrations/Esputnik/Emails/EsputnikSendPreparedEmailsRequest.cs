using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public class EsputnikSendPreparedEmailsRequest
{
    [JsonPropertyName("email")]
    public required bool IsEmail { get; set; }

    [JsonPropertyName("recipients")]
    public required IEnumerable<EsputnikSendPreparedEmailsRecipientRequest> Recipients { get; set; }
}
