#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ActivityType : BaseCodeLookup
{
    public byte[]? TypeImage { get; set; }
    public override string ToString() => Name;
}
#nullable disable
