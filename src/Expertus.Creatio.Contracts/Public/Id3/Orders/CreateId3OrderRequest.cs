using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Orders;

public record CreateId3OrderRequest
{
    [JsonPropertyName("orderNumber")]
    public string? Number { get; set; }

    [JsonPropertyName("onlinePay")]
    public bool? OnlinePay { get; set; }

    [JsonPropertyName("userId")]
    public string? UserId { get; set; }

    [JsonPropertyName("firstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("tel")]
    public string? Phone { get; set; }

    [JsonPropertyName("edpou")]
    public string? Edrpou { get; set; }

    [JsonPropertyName("company")]
    public string? Company { get; set; }

    [JsonPropertyName("delivery")]
    public CreateId3OrderDeliveryRequest? Delivery { get; set; }

    [JsonPropertyName("items")]
    public IEnumerable<CreateId3OrderLotRequest> Items { get; set; } = null!;
}
