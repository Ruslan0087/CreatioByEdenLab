using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public class EsputnikSendPreparedEmailsSingleResponse
{
    [JsonPropertyName("results")]
    public EsputnikSendPreparedEmailsResultResponse Result { get; set; } = null!;
}
