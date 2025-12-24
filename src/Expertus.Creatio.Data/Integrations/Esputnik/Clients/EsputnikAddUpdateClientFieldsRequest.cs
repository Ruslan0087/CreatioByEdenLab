using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Clients;

public record EsputnikAddUpdateClientFieldsRequest
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("value")]
    public string Value { get; set; } = default!;

    public EsputnikAddUpdateClientFieldsRequest()
    {
    }

    public EsputnikAddUpdateClientFieldsRequest(string id, string value)
    {
        Id = id;
        Value = value;
    }
}
