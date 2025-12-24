#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record AdCampaign : BaseEntity
{
    public string CampaignName { get; set; } = null!;
    public Guid? PlatformId { get; set; }
    public Guid? StatusId { get; set; }
    public int Reach { get; set; }
    public int Impressions { get; set; }
    public string? AdCampaignId { get; set; }
    public decimal Frequency { get; set; }
    public decimal CTR { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? CreatedDate { get; set; }
    public decimal CPM { get; set; }
    public decimal CPC { get; set; }
    public int Clicks { get; set; }
    public decimal AmountSpent { get; set; }
    public Guid? AdAccountId { get; set; }
    public decimal PrimaryAmountSpent { get; set; }
    public string? AdAccountCurrency { get; set; }
    public int Submissions { get; set; }
    public int Contacts { get; set; }
    public decimal CostPerSubmission { get; set; }
    public decimal CostPerContact { get; set; }
    public AdPlatform? Platform { get; set; }
    public AdCampaignStatus? Status { get; set; }
    public AdAccount? AdAccount { get; set; }

    public override string ToString() => CampaignName;
}
#nullable disable
