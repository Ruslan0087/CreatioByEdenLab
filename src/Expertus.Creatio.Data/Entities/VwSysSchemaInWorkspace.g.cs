#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record VwSysSchemaInWorkspace : BaseEntity
{
    public Guid UId { get; set; }
    public string? Name { get; set; }
    public string? Caption { get; set; }
    public string? ManagerName { get; set; }
    public Guid? ParentId { get; set; }
    public bool ExtendParent { get; set; }
    public bool IsChanged { get; set; }
    public bool IsLocked { get; set; }
    public byte[]? MetaData { get; set; }
    public DateTime? MetaDataModifiedOn { get; set; }
    public Guid? SysPackageId { get; set; }
    public Guid? PackageUId { get; set; }
    public Guid? SysWorkspaceId { get; set; }
    public string? Description { get; set; }
    public bool NeedUpdateSourceCode { get; set; }
    public bool NeedUpdateStructure { get; set; }
    public bool NeedInstall { get; set; }
    public SysSchema? Parent { get; set; }
    public SysPackage? SysPackage { get; set; }
    public SysWorkspace? SysWorkspace { get; set; }

    public override string ToString() => Caption!;
}
#nullable disable
