#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SupplyPaymentElement : SupplyPayment
{
    public DateTime DatePlan { get; set; }
    public DateTime? DateFact { get; set; }
    public Guid? StateId { get; set; }
    public decimal AmountPlan { get; set; }
    public decimal AmountFact { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? OrderId { get; set; }
    public string Name { get; set; } = null!;
    public Guid? PreviousElementId { get; set; }
    public Guid? InvoiceId { get; set; }
    public decimal PrimaryAmountPlan { get; set; }
    public decimal PrimaryAmountFact { get; set; }
    public string? Products { get; set; }
    public Guid? ContractId { get; set; }
    public SupplyPaymentState? State { get; set; }
    public OrderProduct? Product { get; set; }
    public Order? Order { get; set; }
    public SupplyPaymentElement? PreviousElement { get; set; }
    public Invoice? Invoice { get; set; }
    public Contract? Contract { get; set; }

    public override string ToString() => Name;
}
#nullable disable
