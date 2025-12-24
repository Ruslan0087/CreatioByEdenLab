#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcMacroJobLookup : BaseLookup, ISoftDeleteEntity
{
    public string? BtcMacroJobId3 { get; set; }
    public bool RecordInactive { get; set; }
    public override string ToString() => Name;
}
#nullable disable
