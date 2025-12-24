#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Communication : BaseCodeLookup
{

    public Guid? ImageLinkId { get; set; }

    public SysImage? ImageLink { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
