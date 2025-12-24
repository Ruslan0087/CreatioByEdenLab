#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Account : BaseEntity
{
    public string Name { get; set; } = null!;
    public Guid? OwnerId { get; set; }
    public Guid? OwnershipId { get; set; }
    public Guid? PrimaryContactId { get; set; }
    public Guid? ParentId { get; set; }
    public Guid? IndustryId { get; set; }
    public string? Code { get; set; }
    public Guid? TypeId { get; set; }
    public string? Phone { get; set; }
    public string? AdditionalPhone { get; set; }
    public string? Fax { get; set; }
    public string? Web { get; set; }
    public Guid? AddressTypeId { get; set; }
    public string? Address { get; set; }
    public Guid? CityId { get; set; }
    public Guid? RegionId { get; set; }
    public string? Zip { get; set; }
    public Guid? CountryId { get; set; }
    public Guid? AccountCategoryId { get; set; }
    public Guid? EmployeesNumberId { get; set; }
    public Guid? AnnualRevenueId { get; set; }
    public string? Notes { get; set; }
    public byte[]? Logo { get; set; }
    public string? AlternativeName { get; set; }
    public string? GPSN { get; set; }
    public string? GPSE { get; set; }
    public Guid? AccountLogoId { get; set; }
    public Guid? BtcEnterpriseTypeId { get; set; }
    public string? BtcPIN { get; set; }
    public bool BtcCorporateClient { get; set; }
    public Guid? BtcJobId { get; set; }
    public Guid? PriceListId { get; set; }
    public string? AUM { get; set; }
    public int Completeness { get; set; }
    public bool BtcNonPayerPDV { get; set; }
    public bool BtcParentCheckbox { get; set; }
    public bool BtcLPR { get; set; }
    public string BtcEDRPOU1 { get; set; } = null!;
    public string? BtcDRFO1 { get; set; }
    public string? BtcIPN { get; set; }
    public string? BtcEvaluationOfExpressAnalysis { get; set; }
    public string? BtcEDRPOUCode { get; set; }
    public string? BtcNameContactPerson { get; set; }
    public string? BtcStatus { get; set; }
    public DateTime? BtcActualDate { get; set; }
    public string? BtcExpressAnalysisIndex { get; set; }
    public string? BtcExpressAnalysisUrl { get; set; }
    public int BtcTotalMaxCaution { get; set; }
    public int BtcTotalAverageCaution { get; set; }
    public DateTime? BtcExpressAnalysisActualDate { get; set; }
    public DateTime? BtcCheckDate { get; set; }
    public string? BtcResultAggressorOnYouControl { get; set; }
    public int BtcNumberSuspiciousFactors { get; set; }
    public string? BtcNumberImportantFactors { get; set; }
    public int BtcNumImportantFactors { get; set; }
    public string? BtcFullName { get; set; }
    public Guid? BtcLegalFormLookupId { get; set; }
    public Guid? BtcTypesPersonLookupId { get; set; }
    public string? BtcCodePDV { get; set; }
    public bool BtcPayerPDV { get; set; }
    public string? BtcFullNameMTSFER { get; set; }
    public DateTime? BtcUpdateInformationDate { get; set; }
    public int BtcClassicUcd { get; set; }
    public string? BtcMainEmail { get; set; }
    public string? BtcEnglishShortName { get; set; }
    public string? BtcEnglishFullName { get; set; }
    public bool Btc1CTrigger { get; set; }
    public bool BtcDouble { get; set; }
    public bool BtcBudget { get; set; }
    public string? EdlRegistrationNumber { get; set; }
    public DateTime? EdlRegistrationDate { get; set; }
    public Contact? Owner { get; set; }
    public AccountOwnership? Ownership { get; set; }
    public Contact? PrimaryContact { get; set; }
    public Account? Parent { get; set; }
    public AccountIndustry? Industry { get; set; }
    public AccountType? Type { get; set; }
    public AddressType? AddressType { get; set; }
    public City? City { get; set; }
    public Region? Region { get; set; }
    public Country? Country { get; set; }
    public AccountCategory? AccountCategory { get; set; }
    public AccountEmployeesNumber? EmployeesNumber { get; set; }
    public AccountAnnualRevenue? AnnualRevenue { get; set; }
    public SysImage? AccountLogo { get; set; }
    public BtcEnterpriseTypesLookup? BtcEnterpriseType { get; set; }
    public Job? BtcJob { get; set; }
    public Pricelist? PriceList { get; set; }
    public BtcLegalForm? BtcLegalFormLookup { get; set; }
    public BtcTypesPerson? BtcTypesPersonLookup { get; set; }

    public override string ToString() => Name;
}
#nullable disable
