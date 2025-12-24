#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcLegalForm : BaseEntity
{
    public string? Name { get; set; }
    public bool IsBudgetary { get; set; }
    public override string ToString() => Name!;
}
#nullable disable
