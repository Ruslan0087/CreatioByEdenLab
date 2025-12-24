#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Job : BaseLookup, ISoftDeleteEntity
{
    public Guid? BtcMacroJobId { get; set; }
    public string? BtcJobId3 { get; set; }
    public bool RecordInactive { get; set; }
    public BtcMacroJobLookup? BtcMacroJob { get; set; }

    public override string ToString() => Name;
}
#nullable disable
