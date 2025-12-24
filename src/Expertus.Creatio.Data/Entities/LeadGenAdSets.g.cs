#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record LeadGenAdSets : BaseLookup
{
    public string? SocialAdSetId { get; set; }
    public Guid? LeadGenNetworkTypeId { get; set; }
    public LeadGenNetworkType? LeadGenNetworkType { get; set; }

    public override string ToString() => Name;
}
#nullable disable
