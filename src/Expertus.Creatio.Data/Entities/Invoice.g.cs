#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Invoice : BaseEntity
{
    public string? Number { get; set; }
    public DateTime StartDate { get; set; }
    public decimal PrimaryAmount { get; set; }
    public decimal PrimaryPaymentAmount { get; set; }
    public Guid PaymentStatusId { get; set; }
    public Guid OwnerId { get; set; }
    public Guid? SupplierBillingInfoId { get; set; }
    public bool RemindToOwner { get; set; }
    public DateTime? RemindToOwnerDate { get; set; }
    public Guid? CustomerBillingInfoId { get; set; }
    public Guid CurrencyId { get; set; }
    public decimal CurrencyRate { get; set; }
    public decimal Amount { get; set; }
    public DateTime? DueDate { get; set; }
    public decimal PaymentAmount { get; set; }
    public string? Notes { get; set; }
    public Guid? AccountId { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? SupplierId { get; set; }
    public Guid? OrderId { get; set; }
    public decimal AmountWithoutTax { get; set; }
    public decimal PrimaryAmountWithoutTax { get; set; }
    public decimal PaymentAmountWithoutTax { get; set; }
    public decimal PrimaryPaymentAmountWithoutTax { get; set; }
    public Guid? ContractId { get; set; }
    public bool CreatedFromOrder { get; set; }
    public InvoicePaymentStatus? PaymentStatus { get; set; }
    public Contact? Owner { get; set; }
    public AccountBillingInfo? SupplierBillingInfo { get; set; }
    public AccountBillingInfo? CustomerBillingInfo { get; set; }
    public Currency? Currency { get; set; }
    public Account? Account { get; set; }
    public Contact? Contact { get; set; }
    public Account? Supplier { get; set; }
    public Order? Order { get; set; }
    public Contract? Contract { get; set; }

    public override string ToString() => Number!;
}
#nullable disable
