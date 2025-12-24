#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlEmailCampaignChannel : BaseLookup, ISoftDeleteEntity
{
    public bool RecordInactive { get; set; }
    public override string ToString() => Name;
}
#nullable disable
