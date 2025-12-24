using System.Collections;
using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Clients;

public class EsputnikAddUpdateClientsBulkRequest
{
    [JsonPropertyName("dedupeOn")]
    public string DedupeOn { get; } = "externalCustomerId";

    [JsonPropertyName("customFieldsIDs")]
    public ICollection<string>? CustomFieldsIds { get; set; }

    [JsonPropertyName("contacts")]
    public ICollection<EsputnikAddUpdateClientRequest>? Contacts { get; set; }
}
