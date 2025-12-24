#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseProductEntry : BaseEntity
{
    public string? Name { get; set; }
    public string? Notes { get; set; }
    public Guid? ProductId { get; set; }
    public string? CustomProduct { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public decimal Quantity { get; set; }
    public Guid? UnitId { get; set; }
    public decimal PrimaryPrice { get; set; }
    public decimal Price { get; set; }
    public decimal PrimaryAmount { get; set; }
    public decimal Amount { get; set; }
    public decimal PrimaryDiscountAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal DiscountPercent { get; set; }
    public Guid? TaxId { get; set; }
    public decimal PrimaryTaxAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal PrimaryTotalAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountTax { get; set; }
    public Guid? PriceListId { get; set; }
    public decimal BaseQuantity { get; set; }
    public Product? Product { get; set; }
    public Unit? Unit { get; set; }
    public Tax? Tax { get; set; }
    public Pricelist? PriceList { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
