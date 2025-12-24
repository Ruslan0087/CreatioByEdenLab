#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ActivityPriority : BaseLookup
{
    public byte[]? Img { get; set; }
    public override string ToString() => Name;
}
#nullable disable
