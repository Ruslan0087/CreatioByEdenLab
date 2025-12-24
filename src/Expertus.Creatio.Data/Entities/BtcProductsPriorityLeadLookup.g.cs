#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcProductsPriorityLeadLookup : BaseLookup
{
    public int BtcProductCoefficient { get; set; }
    public string? BtcProductCode { get; set; }
    public override string ToString() => Name;
}
#nullable disable
