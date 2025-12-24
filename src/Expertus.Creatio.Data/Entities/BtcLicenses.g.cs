#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcLicenses : BaseEntity
{
    public string? BtcUcdNumber { get; set; }
    public string? BtcUcdProductCode { get; set; }
    public Guid? BtcUcdProductId { get; set; }
    public DateTime? BtcUcdStartDate { get; set; }
    public DateTime? BtcFinshDate { get; set; }
    public DateTime? BtcUcdPlanDate { get; set; }
    public DateTime? BtcUcdPaymentDate { get; set; }
    public Guid? BtcUcdContactId { get; set; }
    public string? BtcUcdEmail { get; set; }
    public string? BtcUcdSurname { get; set; }
    public string? BtcUcdName { get; set; }
    public string? BtcUcdSecondName { get; set; }
    public string? BtcUcdPhoneCode { get; set; }
    public string? BtcUcdPhone { get; set; }
    public string? BtcUcdContragent { get; set; }
    public Guid? BtcUcdContragentLookId { get; set; }
    public string? BtcUcdIpn { get; set; }
    public string? BtcUcdPIN { get; set; }
    public string? BtcUcdEmailManager1 { get; set; }
    public string? BtcUcdEmailManager2 { get; set; }
    public Guid? BtcUcdManager1Id { get; set; }
    public Guid? BtcUcdManager2Id { get; set; }
    public Guid? BtcPricelistId { get; set; }
    public bool BtcUcdGarantyPayment { get; set; }
    public Guid? BtcUcdTypeId { get; set; }
    public Guid? BtcOrderId { get; set; }
    public Guid? BtcLotId { get; set; }
    public Guid? BtcReceiverId { get; set; }
    public string? BtcUcdContactPIN { get; set; }
    public Guid? BtcUKDStageId { get; set; }
    public Guid? BtcContactId { get; set; }
    public Guid? BtcLeadId { get; set; }
    public Guid? BtcLookup1Id { get; set; }
    public DateTime? BtcDatetime1 { get; set; }
    public Guid? BtcExperienceId { get; set; }
    public string? BtcEmailActive { get; set; }
    public string? BtcPINactive { get; set; }
    public string? BtcBitrixIDActive { get; set; }
    public int BtcPeriod { get; set; }
    public int BtcPeriodPlus { get; set; }
    public int BtcInterval { get; set; }
    public Guid? BtcRenewalUKDId { get; set; }
    public bool BtcRenewalUKDBoolean { get; set; }
    public Guid? BtcRenewalUKDTypeId { get; set; }
    public Guid? BtcReceiver2Id { get; set; }
    public Guid? BtcProductFormatId { get; set; }
    public string? BtcUcdLink { get; set; }
    public string? BtcSendLicensErrorText { get; set; }
    public Guid? BtcLeadPPMainId { get; set; }
    public bool BtcSendedInID3 { get; set; }
    public bool IsAutoactivated { get; set; }
    public Product? BtcUcdProduct { get; set; }
    public Contact? BtcUcdContact { get; set; }
    public Account? BtcUcdContragentLook { get; set; }
    public Contact? BtcUcdManager1 { get; set; }
    public Contact? BtcUcdManager2 { get; set; }
    public Pricelist? BtcPricelist { get; set; }
    public BtcUcdType? BtcUcdType { get; set; }
    public Order? BtcOrder { get; set; }
    public BtcLot? BtcLot { get; set; }
    public Contact? BtcReceiver { get; set; }
    public BtcUKDStageLook? BtcUKDStage { get; set; }
    public Contact? BtcContact { get; set; }
    public Lead? BtcLead { get; set; }
    public Contact? BtcLookup1 { get; set; }
    public BtcBtcSubscriptionLookup? BtcExperience { get; set; }
    public BtcLicenses? BtcRenewalUKD { get; set; }
    public BtcBtcRenewalUKDTypeLookup? BtcRenewalUKDType { get; set; }
    public Account? BtcReceiver2 { get; set; }
    public BtcProductFormatLook? BtcProductFormat { get; set; }
    public Lead? BtcLeadPPMain { get; set; }

    public override string ToString() => BtcUcdNumber!;
}
#nullable disable
