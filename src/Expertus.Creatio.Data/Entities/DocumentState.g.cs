#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record DocumentState : BaseLookup
{
    public int Position { get; set; }
    public override string ToString() => Name;
}
#nullable disable
