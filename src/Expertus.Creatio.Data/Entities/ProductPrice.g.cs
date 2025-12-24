#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ProductPrice : BaseEntity
{
    public Guid? ProductId { get; set; }
    public Guid CurrencyId { get; set; }
    public Guid? TaxId { get; set; }
    public decimal Price { get; set; }
    public Guid PriceListId { get; set; }
    public Product? Product { get; set; }
    public Currency? Currency { get; set; }
    public Tax? Tax { get; set; }
    public Pricelist? PriceList { get; set; }
}
#nullable disable
