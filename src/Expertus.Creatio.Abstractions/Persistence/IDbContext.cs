using Edenlab.Creatio.EntityFramework;
using Edenlab.Creatio.EntityFramework.Infrastructure;
using Expertus.Creatio.Data.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Persistence;

public interface IDbContext
{
    DbSet<Account> Accounts { get; }
    DbSet<Lead> Leads { get; }
    DbSet<EdlLeadImport> LeadImports { get; }
    DbSet<Order> Orders { get; }
    DbSet<ContactCommunication> ContactCommunications { get; }
    DbSet<City> Cities { get; }
    DbSet<Contact> Contacts { get; }
    DbSet<Activity> Activities { get; }
    DbSet<BtcManagersSupportGroups> ManagersSupportGroups { get; }
    DbSet<EdlEsputnikAccount> EsputnikAccounts { get; }
    DbSet<EdlEsputnikAccountDirection> EsputnikAccountDirections { get; }
    DbSet<EdlEsputnikCustomField> EsputnikCustomFields { get; }
    DbSet<EdlEmailCampaign> EmailCampaigns { get; }
    DbSet<EdlEmailCampaignAudience> EmailCampaignAudiences { get; }
    DbSet<BtcMcferCampaign> McferCampaigns { get; }
    DbSet<EdlDirectionInContact> ContactDirections { get; }
    DbSet<Job> Jobs { get; }
    DbSet<Product> Products { get; }
    DbSet<BtcCampaniaEventLook> BtcCampaniaEventLooks { get; }
    DbSet<BtcCampaniaEventsDetail> BtcCampaniaEventsDetails { get; }
    DbSet<BtcProductsInCampania> BtcProductsInCampanias { get; }
    DbSet<EdlJobDirection> JobDirections { get; }
    DbSet<BtcUcdType> UcdTypes { get; }
    DbSet<BtcPositionScoringConditionsDetail> PositionScoringConditionsDetails { get; }
    DbSet<BtcScoringEvent> ScoringEvents { get; }
    DbSet<BtcProductsPriorityLeadLookup> ProductsPriorityLeadLookups { get; }
    DbSet<OrderProduct> OrderProducts { get; }
    DbSet<Contract> Contracts { get; }
    DbSet<BtcPINCode> PinCodes { get; }
    DbSet<BtcLicensesCode> BtcLicenseCodes { get; }
    DbSet<BtcReceipt> Receipts { get; }
    DbSet<BtcProductScoringConditionsDetail> ProductScoringConditionsDetails { get; }
    DbSet<BtcLotOrganization> BtcLotOrganizations { get; }
    DbSet<ContactCareer> ContactCareers { get; }
    DbSet<SysModule> SysModules { get; }
    DbSet<SysModuleReport> SysModuleReports { get; }
    DbSet<SysModuleReportTable> SysModuleReportTables { get; }
    DbSet<BtcLicenses> Licenses { get; }
    DbSet<BtcBank> Banks { get; }
    DbSet<ContactAddress> ContactAddresses { get; }
    DbSet<BtcMainDial> MainDials { get; }
    DbSet<BtcLot> Lots { get; }
    DbSet<AccountBillingInfo> AccountBillingInfos { get; }
    DbSet<SocialMessage> SocialMessages { get; }
    DbSet<EdlCampaignParameterInMailing> CampaignParameterInMailings { get; }
    DbSet<EdlInvoiceInOrder> InvoiceInOrders { get; }
    DbSet<EdlOrganizationTemplateOnlineOrder> OrganizationTemplateOnlineOrders { get; }
    DbSet<IncomingCallPhoneNumber> IncomingCallPhoneNumbers { get; }
    DbSet<SysCulture> SysCultures { get; }
    DbSet<IncomingCallPhoneNumberCampaign> IncomingCallPhoneNumberCampaigns { get; }
    DbSet<IncomingCallPhoneNumberCaseCategory> IncomingCallPhoneNumberCaseCategories { get; }
    DbSet<IncomingCallPhoneNumberLeadType> IncomingCallPhoneNumberLeadTypes { get; }
    DbSet<Call> Calls { get; }
    DbSet<AccountAddress> AccountAddresses { get; }
    DbSet<Region> Regions { get; }
    DbSet<Country> Countries { get; }
    DbSet<AccountCommunication> AccountCommunications { get; }
    DbSet<BtcLegalForm> LegalForms { get; }
    DbSet<SysSettingsValue> SysSettingsValues { get; }
    DbSet<AccountBillingInfoFile> AccountBillingInfoFiles { get; }
    DbSet<OrderPrintFormSettingValue> OrderPrintFormSettingValues { get; }
    DbSet<StateProductAndServiceClassifier> StateClassifiers { get; }
    DbSet<AccountTaxForm> AccountTaxForms { get; }
    DbSet<Document> Documents { get; }
    DbSet<DocumentFile> DocumentFiles { get; }
    DbSet<PrintFormSettingRule> PrintFormSettingRules { get; }
    DbSet<PrintFormDocumentType> PrintFormDocumentTypes { get; }
    DbSet<PrintFormSetting> PrintFormSettings { get; }
    DbSet<SysUserSession> SysUserSessions { get; }
    DbSet<EdlNomenclatureAndContractDetail> NomenclatureAndContractDetails { get; }
    DbSet<LeadInQualifyStatus> LeadQualifyStatuses { get; }
    DbSet<NomenclatureDefaultMeasureUnitSetting> NomenclatureDefaultMeasureUnitSettings { get; }
    DbSet<ProductUnit> ProductUnits { get; }
    DbSet<BtcVAT> VATs { get; }

    IDatabaseFacade Database { get; }
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
