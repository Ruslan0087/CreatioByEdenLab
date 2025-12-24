#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ProductUnit : BaseEntity
{
    public Guid? ProductId { get; set; }
    public Guid? UnitId { get; set; }
    public bool IsBase { get; set; }
    public decimal NumberOfBaseUnits { get; set; }
    public string? BtcGuid1C { get; set; }
    public Product? Product { get; set; }
    public Unit? Unit { get; set; }
}
#nullable disable
