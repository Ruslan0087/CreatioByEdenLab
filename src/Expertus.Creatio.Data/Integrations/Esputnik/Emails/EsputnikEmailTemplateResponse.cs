using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Emails;

public class EsputnikEmailTemplateResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;
}
