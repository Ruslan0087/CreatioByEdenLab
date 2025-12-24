#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Currency : BaseCodeLookup
{
    public string? ShortName { get; set; }
    public string Symbol { get; set; } = null!;
    public int RecalcDirection { get; set; }
    public int Division { get; set; }
    public int CurrecySymbolPosition { get; set; }
    public decimal Rate { get; set; }
    public string? BtcGuid1C { get; set; }
    public override string ToString() => Name;
}
#nullable disable
