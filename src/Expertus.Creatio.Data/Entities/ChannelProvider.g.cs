#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ChannelProvider : BaseLookup
{
    public Guid? IconId { get; set; }
    public string? PageUrl { get; set; }
    public SysImage? Icon { get; set; }

    public override string ToString() => Name;
}
#nullable disable
