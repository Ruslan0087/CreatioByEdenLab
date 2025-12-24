#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record FolderType : BaseCodeImageLookup
{
    public int Order { get; set; }
    public override string ToString() => Name;
}
#nullable disable
