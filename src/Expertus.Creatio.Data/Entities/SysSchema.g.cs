#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysSchema : BaseEntity
{
    public string ManagerName { get; set; } = null!;
    public Guid? LockedById { get; set; }
    public Guid? UId { get; set; }
    public string? Name { get; set; }
    public string? Caption { get; set; }
    public Guid? ParentId { get; set; }
    public byte[]? MetaData { get; set; }
    public Guid? SysPackageId { get; set; }
    public DateTime? MetaDataModifiedOn { get; set; }
    public bool ExtendParent { get; set; }
    public string? Description { get; set; }
    public bool IsChanged { get; set; }
    public bool IsLocked { get; set; }
    public DateTime? ClientContentModifiedOn { get; set; }
    public string? LastError { get; set; }
    public byte[]? Descriptor { get; set; }
    public bool DenyExtending { get; set; }
    public bool IncludeDependenciesSource { get; set; }
    public string? Checksum { get; set; }
    public DateTime? StructureModifiedOn { get; set; }
    public bool IsNetStandard { get; set; }
    public SysAdminUnit? LockedBy { get; set; }
    public SysSchema? Parent { get; set; }
    public SysPackage? SysPackage { get; set; }

    public override string ToString() => Caption!;
}
#nullable disable
