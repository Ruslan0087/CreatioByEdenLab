#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record VwProcessLib : VwSysSchemaInWorkspace
{
    public bool IsMaxVersion { get; set; }
    public string? TagProperty { get; set; }
    public bool Enabled { get; set; }
    public int Version { get; set; }
    public Guid? ProcessSchemaTypeId { get; set; }
    public Guid? SysSchemaId { get; set; }
    public bool AddToRunButton { get; set; }
    public bool IsActiveVersion { get; set; }
    public Guid? VersionParentId { get; set; }
    public bool HasStartEvent { get; set; }
    public Guid? VersionParentUId { get; set; }
    public Guid? StartOptionsImageId { get; set; }
    public bool IsProcessTracing { get; set; }
    public ProcessSchemaType? ProcessSchemaType { get; set; }
    public SysImage? StartOptionsImage { get; set; }

    public override string ToString() => Caption!;
}
#nullable disable
