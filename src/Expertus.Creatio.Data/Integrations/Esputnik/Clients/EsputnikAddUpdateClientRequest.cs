using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Clients;

public record EsputnikAddUpdateClientRequest
{
    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("externalCustomerId")]
    public string? ExternalCustomerId { get; set; }

    [JsonPropertyName("channels")]
    public IEnumerable<EsputnikAddUpdateClientChannelRequest>? Channels { get; set; }

    [JsonPropertyName("fields")]
    public IEnumerable<EsputnikAddUpdateClientFieldsRequest>? Fields { get; set; }
}
