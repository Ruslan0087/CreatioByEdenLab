#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmailAudienceSchema : BaseEntity
{
    public Guid EntityObjectId { get; set; }
    public string DisplayName { get; set; } = null!;
    public string? ContactColumn { get; set; }
    public string? EmailAddressColumn { get; set; }
    public Guid? ImageId { get; set; }
    public VwEntityObjects? EntityObject { get; set; }
    public SysImage? Image { get; set; }

    public override string ToString() => DisplayName;
}
#nullable disable
