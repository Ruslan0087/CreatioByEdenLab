#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseFolder : BaseHierarchicalLookup
{
    public Guid? FolderTypeId { get; set; }
    public byte[]? SearchData { get; set; }
    public int OptimizationType { get; set; }
    public FolderType? FolderType { get; set; }

    public override string ToString() => Name;
}
#nullable disable
