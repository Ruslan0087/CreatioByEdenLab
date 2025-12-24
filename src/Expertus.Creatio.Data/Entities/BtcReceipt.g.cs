#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcReceipt : BaseEntity
{
    public string BtcName { get; set; } = null!;
    public string? BtcNotes { get; set; }
    public DateTime? BtcDate { get; set; }
    public decimal BtcAmount { get; set; }
    public Guid? BtcSupplierId { get; set; }
    public Guid? BtcAccountId { get; set; }
    public bool BtcCF { get; set; }
    public decimal BtcUnallocatedAmount { get; set; }
    public Guid? BtcBuyerSupplierDocumentId { get; set; }
    public Guid? BtcReceiptStatusId { get; set; }
    public Guid? BtcCurrencyId { get; set; }
    public bool BtcPaid { get; set; }
    public string? BtcPurposeOfPayment { get; set; }
    public Guid? BtcOwnerId { get; set; }
    public string? BtcComment { get; set; }
    public DateTime? BtcOperationDate { get; set; }
    public string? BtcOperationCode { get; set; }
    public string? BtcCorrespondentAccount { get; set; }
    public string? BtcCorrespondentEdrpou { get; set; }
    public string? BtcCorrespondent { get; set; }
    public string? BtcCorrespondentMFOBank { get; set; }
    public string? BtcCorrespondentBank { get; set; }
    public string? BtcOrganizationEdrpou { get; set; }
    public string? BtcOrganisationMFO { get; set; }
    public string? BtcOrganizationBankAccount { get; set; }
    public string? BtcDocument { get; set; }
    public DateTime? BtcDateDocument { get; set; }
    public Guid? BtcOrderId { get; set; }
    public decimal BtcRaspredelenie { get; set; }
    public Guid? BtcOperationTypeId { get; set; }
    public decimal BtcRozpodileno { get; set; }
    public decimal BtcPovernennya { get; set; }
    public Guid? BtcMainReceiptId { get; set; }
    public Guid? BtcContactId { get; set; }
    public string? BtcHryvnaCover { get; set; }
    public string? BtcDebet { get; set; }
    public bool BtcIsDuplicate { get; set; }
    public bool BtcIsManualRecord { get; set; }
    public string? BtcGuid1C { get; set; }
    public Guid? BtcAccountBillingInfoId { get; set; }
    public Guid? BtcSupplierBillingInfoId { get; set; }
    public Guid? EdlOperationProcessErrorId { get; set; }
    public Account? BtcSupplier { get; set; }
    public Account? BtcAccount { get; set; }
    public BtcBuyerSupplierDocument? BtcBuyerSupplierDocument { get; set; }
    public BtcReceiptStatus? BtcReceiptStatus { get; set; }
    public Currency? BtcCurrency { get; set; }
    public Contact? BtcOwner { get; set; }
    public Order? BtcOrder { get; set; }
    public BtcBtcOperationTypeLookup? BtcOperationType { get; set; }
    public BtcReceipt? BtcMainReceipt { get; set; }
    public Contact? BtcContact { get; set; }
    public AccountBillingInfo? BtcAccountBillingInfo { get; set; }
    public AccountBillingInfo? BtcSupplierBillingInfo { get; set; }
    public EdlOperationProcessError? EdlOperationProcessError { get; set; }

    public override string ToString() => BtcName;
}
#nullable disable
