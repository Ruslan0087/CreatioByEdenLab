using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Esputnik.Clients;

public record EsputnikAddUpdateClientChannelRequest
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = default!;

    [JsonPropertyName("value")]
    public string? Value { get; set; }

    public EsputnikAddUpdateClientChannelRequest()
    {
    }

    public EsputnikAddUpdateClientChannelRequest(string type, string? value)
    {
        Type = type;
        Value = value;
    }
}
