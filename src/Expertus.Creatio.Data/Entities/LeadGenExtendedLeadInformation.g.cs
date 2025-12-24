#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record LeadGenExtendedLeadInformation : BaseEntity
{
    public string? SocialLeadId { get; set; }
    public bool IsOrganicFacebook { get; set; }
    public string? FacebookPlatform { get; set; }
    public Guid? LeadGenLeadFormsId { get; set; }
    public Guid? LeadGenCampaignGroupsId { get; set; }
    public Guid? LeadGenCampaignsId { get; set; }
    public Guid? LeadGenAdSetsId { get; set; }
    public Guid? LeadGenAdsId { get; set; }
    public LeadGenLeadForms? LeadGenLeadForms { get; set; }
    public LeadGenCampaignGroups? LeadGenCampaignGroups { get; set; }
    public LeadGenCampaigns? LeadGenCampaigns { get; set; }
    public LeadGenAdSets? LeadGenAdSets { get; set; }
    public LeadGenAds? LeadGenAds { get; set; }
}
#nullable disable
