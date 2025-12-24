#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlLeadImport : Lead
{
    public bool IsImportCompleted { get; set; }
    public override string ToString() => LeadName!;
}
#nullable disable
