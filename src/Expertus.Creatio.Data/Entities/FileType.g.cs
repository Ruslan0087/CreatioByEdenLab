#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record FileType : BaseCodeLookup
{
    public override string ToString() => Name;
}
#nullable disable
