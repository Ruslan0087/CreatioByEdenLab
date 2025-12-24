#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record CaseOrigin : BaseLookup
{
    public Guid? ImageId { get; set; }
    public SysImage? Image { get; set; }

    public override string ToString() => Name;
}
#nullable disable
