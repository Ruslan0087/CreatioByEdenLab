using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.EntityFramework;
using Edenlab.Creatio.EntityFramework.Models;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using System;

namespace Expertus.Creatio.Infrastructure.Persistence;

public sealed class ExpertusDbContext : DbContext, IDbContext
{
    public ExpertusDbContext(
        IServiceProvider serviceProvider,
        IUserContext userContext)
        : base(serviceProvider, userContext)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<ContactCommunication> ContactCommunications => Set<ContactCommunication>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<BtcManagersSupportGroups> ManagersSupportGroups => Set<BtcManagersSupportGroups>();
    public DbSet<EdlEsputnikAccount> EsputnikAccounts => Set<EdlEsputnikAccount>();
    public DbSet<EdlEsputnikAccountDirection> EsputnikAccountDirections => Set<EdlEsputnikAccountDirection>();
    public DbSet<EdlEsputnikCustomField> EsputnikCustomFields => Set<EdlEsputnikCustomField>();
    public DbSet<EdlEmailCampaign> EmailCampaigns => Set<EdlEmailCampaign>();
    public DbSet<EdlEmailCampaignAudience> EmailCampaignAudiences => Set<EdlEmailCampaignAudience>();
    public DbSet<BtcMcferCampaign> McferCampaigns => Set<BtcMcferCampaign>();
    public DbSet<EdlDirectionInContact> ContactDirections => Set<EdlDirectionInContact>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<BtcCampaniaEventLook> BtcCampaniaEventLooks => Set<BtcCampaniaEventLook>();
    public DbSet<BtcCampaniaEventsDetail> BtcCampaniaEventsDetails => Set<BtcCampaniaEventsDetail>();
    public DbSet<BtcProductsInCampania> BtcProductsInCampanias => Set<BtcProductsInCampania>();
    public DbSet<EdlJobDirection> JobDirections => Set<EdlJobDirection>();
    public DbSet<BtcUcdType> UcdTypes => Set<BtcUcdType>();
    public DbSet<BtcPositionScoringConditionsDetail> PositionScoringConditionsDetails => Set<BtcPositionScoringConditionsDetail>();
    public DbSet<BtcScoringEvent> ScoringEvents => Set<BtcScoringEvent>();
    public DbSet<BtcProductsPriorityLeadLookup> ProductsPriorityLeadLookups => Set<BtcProductsPriorityLeadLookup>();
    public DbSet<OrderProduct> OrderProducts => Set<OrderProduct>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<BtcPINCode> PinCodes => Set<BtcPINCode>();
    public DbSet<BtcLicensesCode> BtcLicenseCodes => Set<BtcLicensesCode>();
    public DbSet<BtcReceipt> Receipts => Set<BtcReceipt>();
    public DbSet<BtcProductScoringConditionsDetail> ProductScoringConditionsDetails => Set<BtcProductScoringConditionsDetail>();
    public DbSet<BtcLotOrganization> BtcLotOrganizations => Set<BtcLotOrganization>();
    public DbSet<ContactCareer> ContactCareers => Set<ContactCareer>();
    public DbSet<SysModule> SysModules => Set<SysModule>();
    public DbSet<SysModuleReport> SysModuleReports => Set<SysModuleReport>();
    public DbSet<SysModuleReportTable> SysModuleReportTables => Set<SysModuleReportTable>();
    public DbSet<BtcLicenses> Licenses => Set<BtcLicenses>();
    public DbSet<EdlLeadImport> LeadImports => Set<EdlLeadImport>();
    public DbSet<BtcBank> Banks => Set<BtcBank>();
    public DbSet<SysCulture> SysCultures => Set<SysCulture>();
    public DbSet<ContactAddress> ContactAddresses => Set<ContactAddress>();
    public DbSet<BtcMainDial> MainDials => Set<BtcMainDial>();
    public DbSet<BtcLot> Lots => Set<BtcLot>();
    public DbSet<AccountBillingInfo> AccountBillingInfos => Set<AccountBillingInfo>();
    public DbSet<SocialMessage> SocialMessages => Set<SocialMessage>();
    public DbSet<EdlCampaignParameterInMailing> CampaignParameterInMailings => Set<EdlCampaignParameterInMailing>();
    public DbSet<EdlInvoiceInOrder> InvoiceInOrders => Set<EdlInvoiceInOrder>();
    public DbSet<EdlOrganizationTemplateOnlineOrder> OrganizationTemplateOnlineOrders => Set<EdlOrganizationTemplateOnlineOrder>();
    public DbSet<IncomingCallPhoneNumber> IncomingCallPhoneNumbers => Set<IncomingCallPhoneNumber>();
    public DbSet<IncomingCallPhoneNumberCaseCategory> IncomingCallPhoneNumberCaseCategories => Set<IncomingCallPhoneNumberCaseCategory>();
    public DbSet<IncomingCallPhoneNumberCampaign> IncomingCallPhoneNumberCampaigns => Set<IncomingCallPhoneNumberCampaign>();
    public DbSet<IncomingCallPhoneNumberLeadType> IncomingCallPhoneNumberLeadTypes => Set<IncomingCallPhoneNumberLeadType>();
    public DbSet<Call> Calls => Set<Call>();
    public DbSet<AccountAddress> AccountAddresses => Set<AccountAddress>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<AccountCommunication> AccountCommunications => Set<AccountCommunication>();
    public DbSet<BtcLegalForm> LegalForms => Set<BtcLegalForm>();
    public DbSet<SysSettingsValue> SysSettingsValues => Set<SysSettingsValue>();
    public DbSet<AccountBillingInfoFile> AccountBillingInfoFiles => Set<AccountBillingInfoFile>();
    public DbSet<OrderPrintFormSettingValue> OrderPrintFormSettingValues => Set<OrderPrintFormSettingValue>();
    public DbSet<StateProductAndServiceClassifier> StateClassifiers => Set<StateProductAndServiceClassifier>();
    public DbSet<AccountTaxForm> AccountTaxForms => Set<AccountTaxForm>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentFile> DocumentFiles => Set<DocumentFile>();
    public DbSet<PrintFormSettingRule> PrintFormSettingRules => Set<PrintFormSettingRule>();
    public DbSet<PrintFormDocumentType> PrintFormDocumentTypes => Set<PrintFormDocumentType>();
    public DbSet<PrintFormSetting> PrintFormSettings => Set<PrintFormSetting>();
    public DbSet<SysUserSession> SysUserSessions => Set<SysUserSession>();
    public DbSet<EdlNomenclatureAndContractDetail> NomenclatureAndContractDetails => Set<EdlNomenclatureAndContractDetail>();
    public DbSet<LeadInQualifyStatus> LeadQualifyStatuses => Set<LeadInQualifyStatus>();
    public DbSet<NomenclatureDefaultMeasureUnitSetting> NomenclatureDefaultMeasureUnitSettings => Set<NomenclatureDefaultMeasureUnitSetting>();
    public DbSet<ProductUnit> ProductUnits => Set<ProductUnit>();
    public DbSet<BtcVAT> VATs => Set<BtcVAT>();

    protected override void OnModelCreating(IModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Contact>()
            .HasMany(x => x.Leads)
            .WithOne(y => y.QualifiedContact!);
        modelBuilder.Entity<Contact>()
            .HasMany(x => x.Careers)
            .WithOne(x => x.Contact!);
        modelBuilder.Entity<Contact>()
            .HasMany(x => x.Communications)
            .WithOne(x => x.Contact!);
        modelBuilder.Entity<Contact>()
            .HasMany(x => x.ContactDirections)
            .WithOne(x => x.Contact!);
        modelBuilder.Entity<Order>()
            .HasMany(x => x.Products)
            .WithOne(x => x.Order!);
        modelBuilder.Entity<BtcLot>()
            .HasMany(x => x.MainDials)
            .WithOne(x => x.BtcLotVNabore!);
        modelBuilder.Entity<Document>()
            .HasMany(x => x.Files)
            .WithOne(x => x.Document!);
    }
}
