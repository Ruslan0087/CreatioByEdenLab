#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlEmailCampaignAudience : BaseEntity
{
    public Guid? EmailCampaignId { get; set; }
    public DateTime? StatusUpdateDate { get; set; }
    public string? Status { get; set; }
    public Guid? ContactId { get; set; }
    public EdlEmailCampaign? EmailCampaign { get; set; }
    public Contact? Contact { get; set; }
}
#nullable disable
