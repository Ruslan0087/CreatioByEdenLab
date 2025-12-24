#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record LeadStatus : BaseLookup, ISoftDeleteEntity
{
    public bool Active { get; set; }
    public bool RecordInactive { get; set; }
    public override string ToString() => Name;
}
#nullable disable
