#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record LeadTypeStatus : BaseLookup
{
    public int Value { get; set; }
    public override string ToString() => Name;
}
#nullable disable
