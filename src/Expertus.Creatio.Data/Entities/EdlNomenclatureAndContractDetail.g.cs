#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlNomenclatureAndContractDetail : BaseLookup
{
    public bool IsActual { get; set; }
    public DateTime ContractDate { get; set; }
    public string ContractNumber { get; set; } = null!;
    public Guid NomenclatureId { get; set; }
    public Product? Nomenclature { get; set; }

    public override string ToString() => ContractNumber;
}
#nullable disable
