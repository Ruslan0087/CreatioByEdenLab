using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Orders;

public class CreateId3OrderResponse : Id3Response
{
    [JsonPropertyName("orderId")]
    public Guid OrderId { get; set; }

    [JsonPropertyName("invoiceURL")]
    public string? InvoiceURL { get; set; }
}
