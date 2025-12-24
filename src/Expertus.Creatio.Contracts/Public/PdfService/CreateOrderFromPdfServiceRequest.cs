using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.PdfService;

public class CreateOrderFromPdfServiceRequest
{
    [JsonPropertyName("contactId")]
    public Guid ContactId { get; set; }

    [JsonPropertyName("campaignParameterId")]
    public Guid CampaignParameterId { get; set; }
}
