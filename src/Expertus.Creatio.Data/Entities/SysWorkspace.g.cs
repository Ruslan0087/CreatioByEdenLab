#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysWorkspace : BaseLookup
{
    public bool IsDefault { get; set; }
    public int Number { get; set; }
    public int Version { get; set; }
    public string? RepositoryUri { get; set; }
    public string? WorkingCopyPath { get; set; }
    public int RepositoryRevisionNumber { get; set; }
    public Guid? BuildODataStartedById { get; set; }
    public Contact? BuildODataStartedBy { get; set; }

    public override string ToString() => Name;
}
#nullable disable
