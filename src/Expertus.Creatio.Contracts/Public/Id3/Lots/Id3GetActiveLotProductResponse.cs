using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Lots;

public class Id3GetActiveLotProductResponse
{
    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("productGuid")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("priceVAT")]
    public decimal PriceVAT { get; set; }

    [JsonPropertyName("priceBase")]
    public decimal PriceBase { get; set; }

    [JsonPropertyName("VAT")]
    public decimal VAT { get; set; }

    [JsonPropertyName("parentGuid")]
    public Guid? ParentGuid { get; set; }
}
