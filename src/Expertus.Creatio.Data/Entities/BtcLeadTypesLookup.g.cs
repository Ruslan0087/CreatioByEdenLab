#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcLeadTypesLookup : BaseLookup
{
    public string? BtcLeadDate { get; set; }
    public string? BtcMarketingEventLead { get; set; }
    public override string ToString() => Name;
}
#nullable disable
