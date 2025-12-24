#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlEsputnikCustomField : BaseLookup
{
    public Guid EsputnikAccountId { get; set; }
    public string ColumnPath { get; set; } = null!;
    public string EsputnikFieldId { get; set; } = null!;
    public bool IsVirtual { get; set; }
    public EdlEsputnikAccount? EsputnikAccount { get; set; }

    public override string ToString() => Name;
}
#nullable disable
