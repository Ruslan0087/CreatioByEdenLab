#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseImageLookup : BaseLookup
{
    public byte[]? Image { get; set; }
    public override string ToString() => Name;
}
#nullable disable
