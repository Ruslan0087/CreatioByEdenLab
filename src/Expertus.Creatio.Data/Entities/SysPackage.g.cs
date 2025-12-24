#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysPackage : BaseLookup
{
    public int Position { get; set; }
    public Guid SysWorkspaceId { get; set; }
    public Guid? UId { get; set; }
    public string? Version { get; set; }
    public string? Maintainer { get; set; }
    public bool Essential { get; set; }
    public string? Annotation { get; set; }
    public bool IsChanged { get; set; }
    public bool IsLocked { get; set; }
    public int InstallType { get; set; }
    public int RepositoryRevisionNumber { get; set; }
    public Guid? SysRepositoryId { get; set; }
    public int Type { get; set; }
    public string? ProjectPath { get; set; }
    public int InstallBehavior { get; set; }
    public string? LicOperations { get; set; }
    public int HierarchyLevel { get; set; }
    public SysWorkspace? SysWorkspace { get; set; }
    public SysRepository? SysRepository { get; set; }

    public override string ToString() => Name;
}
#nullable disable
