#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EventType : BaseLookup
{
    public override string ToString() => Name;
}
#nullable disable
