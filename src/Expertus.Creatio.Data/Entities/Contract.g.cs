#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Contract : BaseEntity
{
    public string? Number { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? TypeId { get; set; }
    public Guid? StateId { get; set; }
    public Guid? AccountId { get; set; }
    public Guid? SupplierBillingInfoId { get; set; }
    public Guid? OwnerId { get; set; }
    public Guid? CustomerBillingInfoId { get; set; }
    public Guid? ContactId { get; set; }
    public string? Notes { get; set; }
    public Guid? ParentId { get; set; }
    public Guid? OurCompanyId { get; set; }
    public Guid? BtcContractContractTypeId { get; set; }
    public Guid? BtcContractAccountId { get; set; }
    public Guid? BtcProxyPersonId { get; set; }
    public string? BtcProxy { get; set; }
    public Guid? BtcOrderId { get; set; }
    public decimal BtcSumm { get; set; }
    public DateTime? BtcPaymentDate1 { get; set; }
    public DateTime? BtcPaymentDate2 { get; set; }
    public DateTime? BtcPaymentDate3 { get; set; }
    public Guid? BtcContactId { get; set; }
    public decimal BtcPayment1 { get; set; }
    public decimal BtcPayment2 { get; set; }
    public decimal BtcPayment3 { get; set; }
    public Guid? BtcPaymentScenarioId { get; set; }
    public decimal BtcPDVSumm { get; set; }
    public DateTime? BtcPaymentDatePostoplata { get; set; }
    public DateTime? BtcPaymentDateAvans { get; set; }
    public decimal BtcSummWithoutPDV { get; set; }
    public string? BtcPrintContract { get; set; }
    public string? BtcGuid1C { get; set; }
    public bool BtcGuarantee { get; set; }
    public Guid? BtcConsigneeId { get; set; }
    public bool BtcSend1C { get; set; }
    public Guid? EdlConsigneeAccountId { get; set; }
    public Guid? CurrencyId { get; set; }
    public decimal CurrencyRate { get; set; }
    public decimal Amount { get; set; }
    public decimal PrimaryAmount { get; set; }
    public Guid? OrderId { get; set; }
    public bool CreatedFromOrder { get; set; }
    public ContractType? Type { get; set; }
    public ContractState? State { get; set; }
    public Account? Account { get; set; }
    public AccountBillingInfo? SupplierBillingInfo { get; set; }
    public Contact? Owner { get; set; }
    public AccountBillingInfo? CustomerBillingInfo { get; set; }
    public Contact? Contact { get; set; }
    public Contract? Parent { get; set; }
    public Account? OurCompany { get; set; }
    public BtcContractTypeLookup? BtcContractContractType { get; set; }
    public Invoice? BtcContractAccount { get; set; }
    public Contact? BtcProxyPerson { get; set; }
    public Order? BtcOrder { get; set; }
    public Contact? BtcContact { get; set; }
    public BtcPaymentMethodLook? BtcPaymentScenario { get; set; }
    public Contact? BtcConsignee { get; set; }
    public Account? EdlConsigneeAccount { get; set; }
    public Currency? Currency { get; set; }
    public Order? Order { get; set; }

    public override string ToString() => Number!;
}
#nullable disable
