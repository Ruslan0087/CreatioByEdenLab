#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record LeadGenCampaigns : BaseLookup
{
    public string? SocialCampaignId { get; set; }
    public Guid? LeadGenNetworkTypeId { get; set; }
    public LeadGenNetworkType? LeadGenNetworkType { get; set; }

    public override string ToString() => Name;
}
#nullable disable
