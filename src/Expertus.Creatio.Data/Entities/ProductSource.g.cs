#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ProductSource : BaseImageLookup
{
    public override string ToString() => Name;
}
#nullable disable
