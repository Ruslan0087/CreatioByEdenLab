using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Lots;

public class Id3GetActiveLotsDataResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("shopCell")]
    public string? ShopCell { get; set; }

    [JsonPropertyName("sumWithDiscount")]
    public decimal SumWithDiscount { get; set; }

    [JsonPropertyName("sum")]
    public decimal Sum { get; set; }

    [JsonPropertyName("startDate")]
    public string? StartDate { get; set; }

    [JsonPropertyName("endDate")]
    public string? EndDate { get; set; }

    [JsonPropertyName("startDateUAC")]
    public string? StartDateUAC { get; set; }

    [JsonPropertyName("endDateUAC")]
    public string? EndDateUAC { get; set; }

    [JsonPropertyName("isGift")]
    public bool IsGift { get; set; }

    [JsonPropertyName("forShopCool")]
    public bool ForShopCool { get; set; }

    [JsonPropertyName("forShopSubscribe")]
    public bool ForShopSubscribe { get; set; }

    [JsonPropertyName("isPromoPrice")]
    public bool IsPromoPrice { get; set; }

    [JsonPropertyName("products")]
    public IEnumerable<Id3GetActiveLotProductResponse>? Products { get; set; }
}
