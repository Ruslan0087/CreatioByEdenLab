#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record OrderStatus : BaseLookup
{
    public int Position { get; set; }
    public bool FinalStatus { get; set; }
    public override string ToString() => Name;
}
#nullable disable
