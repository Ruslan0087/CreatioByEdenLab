#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record FileExtension : BaseLookup
{
    public byte[]? Data { get; set; }
    public string? FileName { get; set; }
    public override string ToString() => Name;
}
#nullable disable
