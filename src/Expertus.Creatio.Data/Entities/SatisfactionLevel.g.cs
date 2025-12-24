#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SatisfactionLevel : BaseLookup
{
    public int Point { get; set; }
    public Guid? StatusId { get; set; }
    public Guid? ImageId { get; set; }
    public bool IsActive { get; set; }
    public CaseStatus? Status { get; set; }
    public SysImage? Image { get; set; }

    public override string ToString() => Name;
}
#nullable disable
