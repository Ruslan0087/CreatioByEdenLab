using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public class EsputnikSendPreparedEmailsResponse
{
    [JsonPropertyName("results")]
    public IEnumerable<EsputnikSendPreparedEmailsResultResponse> Results { get; set; } = null!;
}
