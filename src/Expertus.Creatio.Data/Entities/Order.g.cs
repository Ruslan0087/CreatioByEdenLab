#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Order : BaseEntity
{
    public string? Number { get; set; }
    public Guid? AccountId { get; set; }
    public DateTime Date { get; set; }
    public Guid? OwnerId { get; set; }
    public Guid? StatusId { get; set; }
    public Guid? PaymentStatusId { get; set; }
    public Guid? DeliveryStatusId { get; set; }
    public Guid? ContactId { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ActualDate { get; set; }
    public Guid CurrencyId { get; set; }
    public decimal CurrencyRate { get; set; }
    public decimal Amount { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal PrimaryAmount { get; set; }
    public decimal PrimaryPaymentAmount { get; set; }
    public Guid? SourceOrderId { get; set; }
    public string? Notes { get; set; }
    public string? DeliveryAddress { get; set; }
    public Guid? DeliveryTypeId { get; set; }
    public Guid? PaymentTypeId { get; set; }
    public string? ReceiverName { get; set; }
    public string? Comment { get; set; }
    public string? ContactNumber { get; set; }
    public DateTime? BtcDateFrom { get; set; }
    public Guid? BtcOrganizationId { get; set; }
    public Guid? BtcContractTypeId { get; set; }
    public Guid? BtcPaymentMethodId { get; set; }
    public Guid? BtcOurDetailsId { get; set; }
    public Guid? BtcClientDetailsId { get; set; }
    public string? BtcContactEmail { get; set; }
    public Guid? BtcOrderStageId { get; set; }
    public DateTime? BtcPlanDate { get; set; }
    public DateTime? BtcDateGaranty { get; set; }
    public Guid? BtcStatusGLId { get; set; }
    public DateTime? BtcPaymentDate { get; set; }
    public decimal BtcPaymentPercent { get; set; }
    public Guid? BtcContactEmailLookId { get; set; }
    public decimal BtcVATSum { get; set; }
    public DateTime? BtcContractDate { get; set; }
    public DateTime? BtcDatePaymentOfParts1 { get; set; }
    public DateTime? BtcDatePaymentOfParts2 { get; set; }
    public DateTime? BtcDatePaymentOfParts3 { get; set; }
    public Guid? BtcStatusAgreementId { get; set; }
    public Guid? BtcLeadId { get; set; }
    public decimal BtcPayment1 { get; set; }
    public decimal BtcPayment2 { get; set; }
    public decimal BtcPayment3 { get; set; }
    public Guid? BtcPrescriptId { get; set; }
    public DateTime? BtcDateOfApproval { get; set; }
    public Guid? BtcCaseCategoryId { get; set; }
    public Guid? BtcServiceItemId { get; set; }
    public string? BtcSymptoms { get; set; }
    public decimal BtcSummWithoutVAT { get; set; }
    public bool BtcIsWarranty { get; set; }
    public string? BtcGuid1C { get; set; }
    public bool BtcPaymentMethodChange { get; set; }
    public DateTime? BtcPaymentMethodChangeDate { get; set; }
    public string? EdlCampaign { get; set; }
    public bool CreatedFromOpps { get; set; }
    public Account? Account { get; set; }
    public Contact? Owner { get; set; }
    public OrderStatus? Status { get; set; }
    public OrderPaymentStatus? PaymentStatus { get; set; }
    public OrderDeliveryStatus? DeliveryStatus { get; set; }
    public Contact? Contact { get; set; }
    public Currency? Currency { get; set; }
    public SourceOrder? SourceOrder { get; set; }
    public DeliveryType? DeliveryType { get; set; }
    public PaymentType? PaymentType { get; set; }
    public Account? BtcOrganization { get; set; }
    public BtcContractTypeLookup? BtcContractType { get; set; }
    public BtcPaymentMethodLook? BtcPaymentMethod { get; set; }
    public AccountBillingInfo? BtcOurDetails { get; set; }
    public AccountBillingInfo? BtcClientDetails { get; set; }
    public BtcOrderStageLook? BtcOrderStage { get; set; }
    public BtcStatusGL? BtcStatusGL { get; set; }
    public ContactCommunication? BtcContactEmailLook { get; set; }
    public BtcStatusAgreementLookup? BtcStatusAgreement { get; set; }
    public Lead? BtcLead { get; set; }
    public BtcPrescript? BtcPrescript { get; set; }
    public CaseCategory? BtcCaseCategory { get; set; }
    public ServiceItem? BtcServiceItem { get; set; }

    public override string ToString() => Number!;
}
#nullable disable
