#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record File : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
    public Guid? LockedById { get; set; }
    public DateTime? LockedOn { get; set; }
    public byte[]? Data { get; set; }
    public Guid? TypeId { get; set; }
    public int Version { get; set; }
    public int Size { get; set; }
    public Guid? SysFileStorageId { get; set; }
    public Guid? FileGroupId { get; set; }
    public string? Tag { get; set; }
    public Contact? LockedBy { get; set; }
    public FileType? Type { get; set; }
    public SysFileContentStorage? SysFileStorage { get; set; }
    public FileGroup? FileGroup { get; set; }

    public override string ToString() => Name;
}
#nullable disable
