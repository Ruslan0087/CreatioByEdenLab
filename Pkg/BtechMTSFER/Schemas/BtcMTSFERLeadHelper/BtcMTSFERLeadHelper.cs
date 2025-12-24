using Btech.Base.Entities;
using Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Tasks;

public static class BtcMTSFERLeadHelper
{
    public static void SetLookupColumnValuesInLead(
        Entity lead,
        EntityColumnValueCollection changedColumnValues)
    {
        var data = new BtcBackgroundSetLookupColumnValuesInLeadInfo
        {
            LeadId = lead.PrimaryColumnValue,
            EntityChangedColumnValues = changedColumnValues.Select(x => x.Name).ToArray()
        };

        var logic = new BtcBackgroundSetLookupColumnValuesInLead();
        logic.SetUserConnection(lead.UserConnection);
        logic.Run(data);
    }
}

public class BtcBackgroundSetLookupColumnValuesInLead : IBackgroundTask<BtcBackgroundSetLookupColumnValuesInLeadInfo>, IUserConnectionRequired
{
    private readonly Dictionary<string, Guid> _leadDisqualifyReason = new Dictionary<string, Guid>
    {
        {"Є сформована активність на продовження передплати", new Guid("ecbeb5ea-9e67-464f-b2ee-1ed086387631")},
        {"Є підписка в поточному році", new Guid("df6d98f2-46cd-4789-bb4c-cb50db13381a")},
        {"Є відкрита активність з якою працює менеджер", new Guid("7c5923e2-8c8b-4cb3-99e4-d3137c1dba43")},
        {"Є активна підписка", new Guid("72943a35-6b0c-4c95-902c-f6602508fea7")},
        {"Дата проведення семінару ≤ дати подіі", new Guid("b57c1208-6cb8-4f99-866c-a79510f3aa3b")},
        {"Була активність з цим клієнтом за останні 30 днів", new Guid("f58a6095-3708-4031-9284-939baede5ba0")},
        {"Контакт - співробітник", new Guid("77f9390a-264d-4b82-872a-d30948f7ff57")},
        {"Неіснуючий контакт", new Guid("c2b14562-7f9c-4fa7-be82-dd7daefa068f")},
        {"Немає головного продукта", new Guid("48b55355-15a1-4567-868a-10d3f29188e9")},
        {"Неіснуючий головний продукт", new Guid("bc309cd3-bd8d-4243-81db-f0e12555c1e2")},
        {"Семінари, неіснуюча версія продукта", new Guid("2d875368-57c5-436b-a026-35c7ac472f9d")},
		{"У контакта відсутній номер мобільного телефону", new Guid("51ec8a12-432a-44a1-9b2d-4ec5160ceecc")}
    };
    private UserConnection _userConnection;

    public void SetUserConnection(UserConnection userConnection)
    {
        _userConnection = userConnection;
    }

    public void Run(BtcBackgroundSetLookupColumnValuesInLeadInfo data)
    {
        try
        {
            var leadId = data.LeadId;
            var entity = BtcEntityHelperBase.GetEntity("Lead", leadId, _userConnection, false);
            if (entity is null)
            {
                return;
            }

            entity.UseAdminRights = false;

            var contactTypeId = OnBitrixNotChanged(data.EntityChangedColumnValues, entity);

            SetQualifiedAccount(entity);

            if (data.EntityChangedColumnValues.Any(x => x == "BtcLeadMainProductId" || x == "BtcCampaniyaTypeId" || x == "JobId"))
            {
                CalculateLeadPriority(entity, _userConnection);
            }

            entity.SetColumnValue("BtcProcessingPassed", true);

            if (entity.GetTypedColumnValue<Guid>("LeadTypeId") != new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f")/*Нові продажі*/)
            {
                entity.Save(false);
                return;
            }

            if (!string.IsNullOrWhiteSpace(entity.GetTypedColumnValue<string>("BtcProductVersionCode"))
                && entity.GetTypedColumnValue<Guid>("BtcProductVersionId") == Guid.Empty
                && entity.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId") == new Guid("99992a76-e28b-49af-b796-1aa068842ed6"))//Семінари
            {
                SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Семінари, неіснуюча версія продукта"]);
                entity.Save(false);
                return;
            }

            if (entity.GetTypedColumnValue<int>("BtcBitrixId") != 0 && entity.GetTypedColumnValue<Guid>("QualifiedContactId") == Guid.Empty)
            {
                SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Неіснуючий контакт"]);
                entity.Save(false);
                return;
            }

			if (string.IsNullOrWhiteSpace(entity.GetTypedColumnValue<string>("MobilePhone")))
			{
				SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["У контакта відсутній номер мобільного телефону"]);
                entity.Save(false);
                return;
			}

            if (string.IsNullOrWhiteSpace(entity.GetTypedColumnValue<string>("BtcMainProductCode")))
            {
                SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Немає головного продукта"]);
                entity.Save(false);
                return;
            }

            if (!string.IsNullOrWhiteSpace(entity.GetTypedColumnValue<string>("BtcMainProductCode")) &&
                entity.GetTypedColumnValue<Guid>("BtcLeadMainProductId") == Guid.Empty)
            {
                SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Неіснуючий головний продукт"]);
                entity.Save(false);
                return;
            }

            if (contactTypeId == new Guid("60733efc-f36b-1410-a883-16d83cab0980"))//Співробітник
            {
                SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Контакт - співробітник"]);
                entity.Save(false);
                return;
            }

            if (entity.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId") == new Guid("631a9c25-d83b-4456-844b-fb508aba7e4a") /*Періодика*/
                || entity.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId") == new Guid("dfe7897c-8cf3-4544-9a8b-112070d572af") /*Довідкові системи*/)
            {
                if (ProcessPeriodicalLeads(entity))
                {
                    return;
                }
            }
            else if (entity.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId") == new Guid("99992a76-e28b-49af-b796-1aa068842ed6") /*Семінари*/)
            {
                if (ProcessSeminarLeads(entity))
                {
                    return;
                }
            }
            else if (entity.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId") == new Guid("5e33103c-8abb-476e-9a00-f54db5597ab1") /*Школа*/)
            {
                if (ProcessSchoolLeads(entity))
                {
                    return;
                }
            }

            entity.Save(false);
        }
        catch (Exception ex)
        {
            LogManager.GetLogger("Error").Error("Error in BtcBackgroundSetLookupColumnValuesInLead.Run", ex);
        }
    }

    private bool ProcessSchoolLeads(Entity entity) {
        var checkDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 1);
        var contactUkd = FetchSchoolLicenses(entity);
        if (contactUkd.Count > 0) {
            SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Є підписка в поточному році"]);
            entity.Save(false);
            return true;
        }

        var contactActivity = FetchSchoolActivity(entity, checkDate);
        if (contactActivity == null)
        {
            return false;
        }

        var leadTypeId = contactActivity.GetTypedColumnValue<Guid>("Lead_LeadTypeId");
        if (leadTypeId == new Guid("79077f7f-dca2-4862-a869-171d66ba7751") /*Продовження передплат*/) {
            SetValuesInDisqualifiedLead(entity,
                _leadDisqualifyReason["Є сформована активність на продовження передплати"]);
            entity.Save(false);
            return true;
        }

        if (leadTypeId != new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f") /*Нові продажі*/)
        {
            return false;
        }

        var resultTypeId = contactActivity.GetTypedColumnValue<Guid>("BtcResultTypeId");
        var callResultId = contactActivity.GetTypedColumnValue<Guid>("BtcCallResultId");
        if (resultTypeId == Guid.Empty && callResultId == Guid.Empty)
        {
            SetValuesInDisqualifiedLead(entity,
                _leadDisqualifyReason["Є відкрита активність з якою працює менеджер"]);
            entity.Save(false);
            return true;
        }

        SetValuesInDisqualifiedLead(entity,
            _leadDisqualifyReason["Була активність з цим клієнтом за останні 30 днів"]);
        entity.Save(false);
        return true;
    }

    private bool ProcessSeminarLeads(Entity entity) {
        var checkDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 1);
        var leadProductVersionId = entity.GetTypedColumnValue<Guid>("BtcProductVersionId");
        var eventDate = entity.GetTypedColumnValue<DateTime>("BtcEventDate");
        var contactUkd = FetchActiveCurrentYearLicenses(entity);
        if (contactUkd.Count > 0) {
            SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Є підписка в поточному році"]);
            entity.Save(false);
            return true;
        }

        var leadProductVersionEntity = BtcEntityHelperBase.GetEntity("Product", leadProductVersionId, _userConnection);
        if (leadProductVersionEntity != null) {
            var seminarDate = leadProductVersionEntity.GetTypedColumnValue<DateTime>("BtcSeminarDate");
            if (seminarDate <= eventDate) {
                SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Дата проведення семінару ≤ дати подіі"]);
                entity.Save(false);
                return true;
            }
        }

        var contactActivity = FetchSubscriptionRenewalActivity(entity, checkDate);
        if (contactActivity == null)
        {
            return false;
        }

        var leadTypeId = contactActivity.GetTypedColumnValue<Guid>("Lead_LeadTypeId");
        if (leadTypeId == new Guid("79077f7f-dca2-4862-a869-171d66ba7751") /*Продовження передплат*/) {
            SetValuesInDisqualifiedLead(entity,
                _leadDisqualifyReason["Є сформована активність на продовження передплати"]);
            entity.Save(false);
            return true;
        }

        if (leadTypeId != new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f") /*Нові продажі*/)
        {
            return false;
        }

        SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Є відкрита активність з якою працює менеджер"]);
        entity.Save(false);
        return true;

    }

    private bool ProcessPeriodicalLeads(Entity entity) {
        var checkDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 1);
        var contactUkd = FetchActiveLicenses(entity);
        if (contactUkd.Count > 0) {
            SetValuesInDisqualifiedLead(entity, _leadDisqualifyReason["Є активна підписка"]);
            entity.Save(false);
            return true;
        }
        var contactActivity = FetchReferenceSystemsActivity(entity, checkDate);
        if (contactActivity == null)
        {
            return false;
        }

        var leadTypeId = contactActivity.GetTypedColumnValue<Guid>("Lead_LeadTypeId");
        if (leadTypeId == new Guid("79077f7f-dca2-4862-a869-171d66ba7751") /*Продовження передплат*/) {
            SetValuesInDisqualifiedLead(entity,
                _leadDisqualifyReason["Є сформована активність на продовження передплати"]);
            entity.Save(false);
            return true;
        }

        if (leadTypeId != new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f") /*Нові продажі*/)
        {
            return false;
        }

        var resultTypeId = contactActivity.GetTypedColumnValue<Guid>("BtcResultTypeId");
        var callResultId = contactActivity.GetTypedColumnValue<Guid>("BtcCallResultId");
        if (resultTypeId == Guid.Empty && callResultId == Guid.Empty)
        {
            SetValuesInDisqualifiedLead(entity,
                _leadDisqualifyReason["Є відкрита активність з якою працює менеджер"]);
            entity.Save(false);
            return true;
        }

        SetValuesInDisqualifiedLead(entity,
            _leadDisqualifyReason["Була активність з цим клієнтом за останні 30 днів"]);
        entity.Save(false);
        return true;
    }

    private static void SetValuesInDisqualifiedLead(Entity lead, Guid leadDisqualifyReason)
    {
        lead.SetColumnValue("QualifyStatusId", new Guid("802f8fa9-259f-42a3-b886-82119d9ffabb"));
        lead.SetColumnValue("LeadDisqualifyReasonId", leadDisqualifyReason);
    }

    public static void CalculateLeadPriority(Entity lead, UserConnection userConnection)
    {
        var contactLeadMainProductId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
        var contactLeadJobId = lead.GetTypedColumnValue<Guid>("JobId");
		var leadTypeId = lead.GetTypedColumnValue<Guid>("LeadTypeId");
        var filterJobPriority = new Dictionary<string, object>
        {
            { "BtcMainProduct", contactLeadMainProductId },
            { "BtcTitle", contactLeadJobId }
        };

        var contactLeadMarketingEventId = lead.GetTypedColumnValue<Guid>("BtcMarketingEventId");
        var contactLeadMainProductTypeId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId");
        var filterEventPriority = new Dictionary<string, object>
        {
            { "BtcMainProductType", contactLeadMainProductTypeId },
            { "BtcMarketingEvent", contactLeadMarketingEventId }
        };

        var filterCampaignPriority = new Dictionary<string, object>
        {
            { "BtcLeadType",  leadTypeId},
            { "BtcMainProduct", contactLeadMainProductId }
        };

        var jobPriority = GetCoefficient("BtcPositionScoringConditionsDetail", filterJobPriority, userConnection);
        var eventPriority = GetCoefficient("BtcScoringEvent", filterEventPriority, userConnection);
        var productPriority = GetCoefficient("BtcProductScoringConditionsDetail", filterCampaignPriority, userConnection);
        var activityPriorityValue = jobPriority * eventPriority * productPriority * 10;
		lead.SetColumnValue("BtcEventCoefficient", eventPriority);
		lead.SetColumnValue("BtcJobCoefficient", jobPriority);
		lead.SetColumnValue("BtcProductCoefficient", productPriority);
        lead.SetColumnValue("BtcActivityPriority", activityPriorityValue);
    }

    private static int GetCoefficient(string entityName, Dictionary<string, object> filter, UserConnection userConnection)
    {
        var priorityDetailEntity = BtcEntityHelperBase.GetEntity(entityName, filter, userConnection);
        if (priorityDetailEntity is null)
        {
            return 1;
        }

        switch (entityName) {
            case "BtcPositionScoringConditionsDetail":
                return priorityDetailEntity.GetTypedColumnValue<int>("BtcTitleCoefficient");
            case "BtcScoringEvent":
                return priorityDetailEntity.GetTypedColumnValue<int>("BtcRatio");
            case "BtcProductScoringConditionsDetail":
                return priorityDetailEntity.GetTypedColumnValue<int>("BtcProductCoefficient");
            default:
                return 1;
        }
    }

    private Guid GetJobIdById3Id(string id3Id)
    {
        var select = (Select)new Select(_userConnection)
            .Column("Id")
            .From("Job")
            .Where("BtcJobId3").IsEqual(Column.Parameter(id3Id));
        return select.ExecuteScalar<Guid>();
    }

    private Guid GetCampaniaEventIdByCode(string campaniaCode)
    {
        var select = (Select)new Select(_userConnection)
            .Column("Id")
            .From("BtcCampaniaEventLook")
            .Where("BtcCampaniaEventId").IsEqual(Column.Parameter(campaniaCode));
        return select.ExecuteScalar<Guid>();
    }

    private Guid GetProductIdByCode(string productCode)
    {
        var select = (Select)new Select(_userConnection)
            .Column("Id")
            .From("Product")
            .Where("Code").IsEqual(Column.Parameter(productCode));
        return select.ExecuteScalar<Guid>();
    }

    private Guid OnBitrixNotChanged(string[] changedColumnValues, Entity entity)
    {
        var codeCampaignEvent = entity.GetTypedColumnValue<string>("BtcCampaniaEventId");
        var bitrixId = entity.GetTypedColumnValue<int>("BtcBitrixId");
        var mainProductCode = entity.GetTypedColumnValue<string>("BtcMainProductCode");

        var versionProductCode = entity.GetTypedColumnValue<string>("BtcProductVersionCode");
        var contactLeadJobId = entity.GetTypedColumnValue<Guid>("JobId");
        var jobId3 = entity.GetTypedColumnValue<string>("BtcJobId3");
        Guid contactTypeId = default;
        var contactId = entity.GetTypedColumnValue<Guid>("QualifiedContactId");
        var leadMainProductId = entity.GetTypedColumnValue<Guid>("BtcLeadMainProductId");

        if (contactLeadJobId == Guid.Empty && !string.IsNullOrWhiteSpace(jobId3) &&
            changedColumnValues.Any(x => x == "BtcJobId3"))
        {
            var jobId = GetJobIdById3Id(jobId3);
            if (jobId != Guid.Empty)
            {
                entity.SetColumnValue("JobId", jobId);
            }
        }
        if (entity.GetTypedColumnValue<Guid>("BtcProductVersionId") == Guid.Empty &&
            !string.IsNullOrWhiteSpace(versionProductCode) &&
            changedColumnValues.Any(x => x == "BtcProductVersionCode"))
        {
            var versionProductId = GetProductIdByCode(versionProductCode);
            if (versionProductId != Guid.Empty)
            {
                entity.SetColumnValue("BtcProductVersionId", versionProductId);
            }
        }
        if (entity.GetTypedColumnValue<Guid>("BtcMarketingEventId") == Guid.Empty &&
            !string.IsNullOrWhiteSpace(codeCampaignEvent) &&
            changedColumnValues.Any(x => x == "BtcCampaniaEventId"))
        {
            var marketingEventId = GetCampaniaEventIdByCode(codeCampaignEvent);
            if (marketingEventId != Guid.Empty)
            {
                entity.SetColumnValue("BtcMarketingEventId", marketingEventId);
            }
        }
        if (contactId == Guid.Empty && !string.IsNullOrWhiteSpace(bitrixId.ToString()) &&
            changedColumnValues.Any(x => x == "BtcBitrixId"))
        {
            var contactByBitrixIdEntity = BtcEntityHelperBase.GetEntities("Contact",
                    new Dictionary<string, object> {
                        { "BtcBitrixId", bitrixId.ToString() }
                    },
                    new List<string> {
                        "BtcPINCode",
                        "Name",
                        "Email",
                        "MobilePhone",
                        "BtcBitrixId",
                        "Type",
                        "Id",
                        "Account.BtcPIN",
                        "Account.Name",
                        "Account"
                    },
                    _userConnection,
                    false,
                    false)
                .FirstOrDefault();
            if (contactByBitrixIdEntity != null)
            {
                contactByBitrixIdEntity.UseAdminRights = false;
                var accountPin = contactByBitrixIdEntity.GetTypedColumnValue<string>("Account_BtcPIN");
                var accountId = contactByBitrixIdEntity.GetTypedColumnValue<Guid>("AccountId");
                var mobilePhone = contactByBitrixIdEntity.GetTypedColumnValue<string>("MobilePhone");
                entity.SetColumnValue("BtcString1", contactByBitrixIdEntity.GetTypedColumnValue<string>("BtcPINCode"));
                entity.SetColumnValue("Contact", contactByBitrixIdEntity.GetTypedColumnValue<string>("Name"));
                entity.SetColumnValue("Email", contactByBitrixIdEntity.GetTypedColumnValue<string>("Email"));
                entity.SetColumnValue("MobilePhone", mobilePhone);
                entity.SetColumnValue("QualifiedContactId", contactByBitrixIdEntity.PrimaryColumnValue);
                entity.SetColumnValue("BtcContragentPin", accountPin);
                if (accountId != Guid.Empty)
                {
                    entity.SetColumnValue("QualifiedAccountId", accountId);
                    entity.SetColumnValue("Account",
                        contactByBitrixIdEntity.GetTypedColumnValue<string>("Account_Name"));
                }
                contactTypeId = contactByBitrixIdEntity.GetTypedColumnValue<Guid>("TypeId");
            }
        }
        if ((leadMainProductId != Guid.Empty || string.IsNullOrWhiteSpace(mainProductCode)) &&
            changedColumnValues.All(x => x != "BtcMainProductCode"))
        {
            return contactTypeId;
        }

        var mainProductEntity = BtcEntityHelperBase.GetEntity("Product",
            new Dictionary<string, object> {
                { "Code", mainProductCode },
                { "Category", new Guid("4ba4d512-a420-4e8e-9bf6-cc876cb4eaab") } //Головний продукт
            },
            _userConnection);
        if (mainProductEntity == null)
        {
            return contactTypeId;
        }

        mainProductEntity.UseAdminRights = false;
        leadMainProductId = mainProductEntity.PrimaryColumnValue;
        entity.SetColumnValue("BtcLeadMainProductId", leadMainProductId);
        var mainProductTypeId = mainProductEntity.GetTypedColumnValue<Guid>("BtcMainProductTypeId");
        if (mainProductTypeId != Guid.Empty)
        {
            entity.SetColumnValue("BtcLeadMainProductTypeId", mainProductTypeId);
        }
        return contactTypeId;
    }

    private void SetQualifiedAccount(Entity entity)
    {
        var accountPin = entity.GetTypedColumnValue<string>("BtcContragentPin");
        var accountId = entity.GetTypedColumnValue<Guid>("QualifiedAccountId");
        if (string.IsNullOrWhiteSpace(accountPin) || accountId != default)
        {
            return;
        }

        var accountEntity = BtcEntityHelperBase.GetEntities("Account",
                new Dictionary<string, object> {
                    { "BtcPIN", accountPin }
                },
                new List<string> {
                    "Name",
                    "Id"
                },
                _userConnection,
                false,
                false)
            .FirstOrDefault();
        if (accountEntity == null)
        {
            return;
        }

        accountEntity.UseAdminRights = false;
        entity.SetColumnValue("Account", accountEntity.GetTypedColumnValue<string>("Name"));
        entity.SetColumnValue("QualifiedAccountId", accountEntity.PrimaryColumnValue);
    }

    private EntityCollection FetchActiveLicenses(Entity entity)
    {
        var contactId = entity.GetTypedColumnValue<Guid>("QualifiedContactId");
        var filterForUkd = new Dictionary<string, object>
        {
            {
                "ContactInUKD",
                new RightGroupFilterOperand
                {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object>
                    {
                        { "BtcUcdContact", contactId },
                        { "BtcReceiver", contactId },
                        { "BtcLookup1", contactId }
                    }
                }
            },
            {
                "BtcUKDStage", new RightGroupFilterOperand
                {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object>
                    {
                        {
                            "BtcUKDStage", new[]
                            {
                                new RightFilterOperand
                                {
                                    ComparisonType = FilterComparisonType.Equal,
                                    Value = "42297a46-4e71-465f-8124-804f1a8d583d"
                                }, //Активний
                                new RightFilterOperand
                                {
                                    ComparisonType = FilterComparisonType.Equal,
                                    Value = "00b00095-1bdf-45e2-8e6b-f54633f8d379"
                                } //Переданий
                            }
                        }
                    }
                }
            },
            {
                "BtcUcdProduct.BtcMainProduct2.BtcMainProductType", new RightGroupFilterOperand
                {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object>
                    {
                        {
                            "BtcUcdProduct.BtcMainProduct2.BtcMainProductType", new[]
                            {
                                new RightFilterOperand
                                {
                                    ComparisonType = FilterComparisonType.Equal,
                                    Value = "dfe7897c-8cf3-4544-9a8b-112070d572af"
                                }, //Довідкові системи
                                new RightFilterOperand
                                {
                                    ComparisonType = FilterComparisonType.Equal,
                                    Value = "631a9c25-d83b-4456-844b-fb508aba7e4a"
                                } //Періодика
                            }
                        }
                    }
                }
            },
            {
                "BtcFinshDate",
                new RightFilterOperand
                {
                    ComparisonType = FilterComparisonType.Greater,
                    Value = entity.GetTypedColumnValue<DateTime>("BtcEventDate")
                }
            },
            { "BtcUcdType", new Guid("b8794283-ea41-4386-aa78-aff0f94c7ffa") } //	Класичний
        };
        var contactUkd = BtcEntityHelperBase.GetEntities(
            "BtcLicenses",
            filterForUkd,
            new List<string> {
                "Id"
            },
            _userConnection,
            false,
            false);
        return contactUkd;
    }

    private Entity FetchReferenceSystemsActivity(Entity entity, DateTime checkDate)
    {
        var contactId = entity.GetTypedColumnValue<Guid>("QualifiedContactId");
        var mainActivityFilter = new Dictionary<string, object>
        {
            {
                "SubFilters", new RightGroupFilterOperand
                {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object>
                    {
                        {
                            "FirstSubFilters", new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.And,
                                Filters = new Dictionary<string, object>
                                {
                                    { "Contact", contactId },
                                    {
                                        "Lead.BtcLeadMainProductType", new RightGroupFilterOperand
                                        {
                                            LogicalOperation = LogicalOperationStrict.Or,
                                            Filters = new Dictionary<string, object>
                                            {
                                                {
                                                    "Lead.BtcLeadMainProductType", new[]
                                                    {
                                                        new RightFilterOperand
                                                        {
                                                            ComparisonType = FilterComparisonType.Equal,
                                                            Value = "dfe7897c-8cf3-4544-9a8b-112070d572af"
                                                        }, //Довідкові системи
                                                        new RightFilterOperand
                                                        {
                                                            ComparisonType = FilterComparisonType.Equal,
                                                            Value = "631a9c25-d83b-4456-844b-fb508aba7e4a"
                                                        } //Періодика
                                                    }
                                                }
                                            }
                                        }
                                    },
                                    {
                                        "Lead.LeadType",
                                        new Guid("79077f7f-dca2-4862-a869-171d66ba7751") /*Продовження передплат*/
                                    },
                                    {
                                        "CreatedOn",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.Greater, Value = checkDate
                                        }
                                    }
                                }
                            }
                        },
                        {
                            "SecondSubFilters", new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.And,
                                Filters = new Dictionary<string, object>
                                {
                                    { "Contact", contactId },
                                    {
                                        "Lead.BtcLeadMainProductType", new RightGroupFilterOperand
                                        {
                                            LogicalOperation = LogicalOperationStrict.Or,
                                            Filters = new Dictionary<string, object>
                                            {
                                                {
                                                    "Lead.BtcLeadMainProductType", new[]
                                                    {
                                                        new RightFilterOperand
                                                        {
                                                            ComparisonType = FilterComparisonType.Equal,
                                                            Value = "dfe7897c-8cf3-4544-9a8b-112070d572af"
                                                        }, //Довідкові системи
                                                        new RightFilterOperand
                                                        {
                                                            ComparisonType = FilterComparisonType.Equal,
                                                            Value = "631a9c25-d83b-4456-844b-fb508aba7e4a"
                                                        } //Періодика
                                                    }
                                                }
                                            }
                                        }
                                    },
                                    {
                                        "Lead.LeadType",
                                        new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f") /*Нові продажі*/
                                    },
                                    {
                                        "BtcResultType",
                                        new[]
                                        {
                                            new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.NotEqual,
                                                Value = new Guid(
                                                    "96512bf1-81ed-4b61-a545-7d28f141ba2a") /*Закрито системою*/
                                            },
                                            new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.IsNotNull, Value = ""
                                            }
                                        }
                                    },
                                    {
                                        "BtcCallResult", new[]
                                        {
                                            new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.NotEqual,
                                                Value = new Guid("08626a17-c2dc-46a4-a7f7-768ff78a9210")
                                            }, //Не дзвонили
                                            new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.IsNotNull, Value = ""
                                            }
                                        }
                                    },
                                    {
                                        "CreatedOn",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.GreaterOrEqual,
                                            Value = DateTime.Now.AddDays(-30)
                                        }
                                    }
                                }
                            }
                        },
                        {
                            "ThirdSubFilters", new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.And,
                                Filters = new Dictionary<string, object>
                                {
                                    { "Contact", contactId },
                                    {
                                        "Lead.BtcLeadMainProductType", new RightGroupFilterOperand
                                        {
                                            LogicalOperation = LogicalOperationStrict.Or,
                                            Filters = new Dictionary<string, object>
                                            {
                                                {
                                                    "Lead.BtcLeadMainProductType", new[]
                                                    {
                                                        new RightFilterOperand
                                                        {
                                                            ComparisonType = FilterComparisonType.Equal,
                                                            Value = "dfe7897c-8cf3-4544-9a8b-112070d572af"
                                                        }, //Довідкові системи
                                                        new RightFilterOperand
                                                        {
                                                            ComparisonType = FilterComparisonType.Equal,
                                                            Value = "631a9c25-d83b-4456-844b-fb508aba7e4a"
                                                        } //Періодика
                                                    }
                                                }
                                            }
                                        }
                                    },
                                    {
                                        "Lead.LeadType",
                                        new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f") /*Нові продажі*/
                                    },
                                    {
                                        "BtcResultType",
                                        new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.IsNull, Value = ""
                                            }
                                    },
                                    {
                                        "BtcCallResult",
                                        new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.IsNull, Value = ""
                                            }
                                    },
                                    {
                                        "CreatedOn",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.GreaterOrEqual,
                                            Value = DateTime.Now.AddDays(-30)
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            },
        };
        var contactActivity = BtcEntityHelperBase.GetEntities("Activity",
                mainActivityFilter,
                new List<string> {
                    "Id",
                    "Lead.LeadType",
                    "BtcResultType",
                    "BtcCallResult"
                },
                _userConnection,
                false,
                false)
            .FirstOrDefault();
        return contactActivity;
    }

    private EntityCollection FetchActiveCurrentYearLicenses(Entity entity)
    {
        var contactId = entity.GetTypedColumnValue<Guid>("QualifiedContactId");
        var leadMainProductId = entity.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
        var leadProductVersionId = entity.GetTypedColumnValue<Guid>("BtcProductVersionId");
        var filterForUkd = new Dictionary<string, object> {
            {
                "ContactInUKD", new RightGroupFilterOperand {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object> {
                        { "BtcUcdContact", contactId },
                        { "BtcReceiver", contactId },
                        { "BtcLookup1", contactId }
                    }
                }
            }, {
                "BtcUKDStage", new RightGroupFilterOperand {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object> {
                        {
                            "BtcUKDStage", new[] {
                                new RightFilterOperand {
                                    ComparisonType = FilterComparisonType.Equal,
                                    Value = "42297a46-4e71-465f-8124-804f1a8d583d"
                                }, //Активний
                                new RightFilterOperand {
                                    ComparisonType = FilterComparisonType.Equal,
                                    Value = "00b00095-1bdf-45e2-8e6b-f54633f8d379"
                                } //Переданий
                            }
                        }
                    }
                }
            },
            { "BtcUcdProduct.BtcMainProduct2", leadMainProductId },
            { "BtcUcdProduct", leadProductVersionId },
            { "BtcUcdType", new Guid("b8794283-ea41-4386-aa78-aff0f94c7ffa") } //	Класичний
        };
        var contactUkd = BtcEntityHelperBase.GetEntities("BtcLicenses",
            filterForUkd,
            new List<string> {
                "Id"
            },
            _userConnection,
            false,
            false);
        return contactUkd;
    }

    private Entity FetchSubscriptionRenewalActivity(Entity entity, DateTime checkDate)
    {
        var contactId = entity.GetTypedColumnValue<Guid>("QualifiedContactId");
        var leadMainProductId = entity.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
        var mainActivityFilter = new Dictionary<string, object>
        {
            {
                "SubFilters",
                new RightGroupFilterOperand
                {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object>
                    {
                        {
                            "FirstSubFilters",
                            new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.And,
                                Filters = new Dictionary<string, object>
                                {
                                    { "Contact", contactId },
                                    { "Lead.BtcLeadMainProduct", leadMainProductId },
                                    {
                                        "Lead.LeadType",
                                        new Guid(
                                            "79077f7f-dca2-4862-a869-171d66ba7751") /*Продовження передплат*/
                                    },
                                    {
                                        "CreatedOn",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.Greater,
                                            Value = checkDate
                                        }
                                    }
                                }
                            }
                        },
                        {
                            "SecondSubFilters",
                            new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.And,
                                Filters = new Dictionary<string, object>
                                {
                                    { "Contact", contactId },
                                    { "Lead.BtcLeadMainProduct", leadMainProductId },
                                    {
                                        "Lead.LeadType",
                                        new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f") /*Нові продажі*/
                                    },
                                    {
                                        "BtcResultType",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.IsNull, Value = ""
                                        }
                                    },
                                    {
                                        "BtcCallResult",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.IsNull, Value = ""
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        };
        var contactActivity = BtcEntityHelperBase.GetEntities("Activity",
                mainActivityFilter,
                new List<string> {
                    "Id",
                    "Lead.LeadType",
                    "BtcResultType",
                    "BtcCallResult"
                },
                _userConnection,
                false,
                false)
            .FirstOrDefault();
        return contactActivity;
    }

    private EntityCollection FetchSchoolLicenses(Entity entity)
    {
        var eventDate = entity.GetTypedColumnValue<DateTime>("BtcEventDate");
        var contactId = entity.GetTypedColumnValue<Guid>("QualifiedContactId");
        var leadMainProductId = entity.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
        var filterForUkd = new Dictionary<string, object> {
            {
                "ContactInUKD", new RightGroupFilterOperand {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object> {
                        { "BtcUcdContact", contactId },
                        { "BtcReceiver", contactId },
                        { "BtcLookup1", contactId }
                    }
                }
            }, {
                "BtcUKDStage", new RightGroupFilterOperand {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object> {
                        {
                            "BtcUKDStage", new[] {
                                new RightFilterOperand {
                                    ComparisonType = FilterComparisonType.Equal,
                                    Value = "42297a46-4e71-465f-8124-804f1a8d583d"
                                }, //Активний
                                new RightFilterOperand {
                                    ComparisonType = FilterComparisonType.Equal,
                                    Value = "00b00095-1bdf-45e2-8e6b-f54633f8d379"
                                } //Переданий
                            }
                        }
                    }
                }
            },
            { "BtcUcdProduct.BtcMainProduct2", leadMainProductId }, {
                "CreatedOn", new[] {
                    new RightFilterOperand {
                        ComparisonType = FilterComparisonType.LessOrEqual,
                        Value = eventDate
                    },
                    new RightFilterOperand {
                        ComparisonType = FilterComparisonType.GreaterOrEqual,
                        Value = DateTime.Now.AddYears(-1)
                    }
                }
            },
            { "BtcUcdType", new Guid("b8794283-ea41-4386-aa78-aff0f94c7ffa") } //	Класичний
        };
        var contactUkd = BtcEntityHelperBase.GetEntities("BtcLicenses",
            filterForUkd,
            new List<string> {
                "Id"
            },
            _userConnection,
            false,
            false);
        return contactUkd;
    }

    private Entity FetchSchoolActivity(Entity entity, DateTime checkDate)
    {
        var contactId = entity.GetTypedColumnValue<Guid>("QualifiedContactId");
        var leadMainProductId = entity.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
        var mainActivityFilter = new Dictionary<string, object>
        {
            {
                "SubFilters", new RightGroupFilterOperand
                {
                    LogicalOperation = LogicalOperationStrict.Or,
                    Filters = new Dictionary<string, object>
                    {
                        {
                            "FirstSubFilters",
                            new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.And,
                                Filters = new Dictionary<string, object>
                                {
                                    { "Contact", contactId },
                                    { "Lead.BtcLeadMainProduct", leadMainProductId },
                                    {
                                        "Lead.LeadType",
                                        new Guid("79077f7f-dca2-4862-a869-171d66ba7751") /*Продовження передплат*/
                                    },
                                    {
                                        "CreatedOn",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.Greater, Value = checkDate
                                        }
                                    }
                                }
                            }
                        },
                        {
                            "SecondSubFilters", new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.And,
                                Filters = new Dictionary<string, object>
                                {
                                    { "Contact", contactId },
                                    { "Lead.BtcLeadMainProduct", leadMainProductId },
                                    {
                                        "Lead.LeadType",
                                        new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f") /*Нові продажі*/
                                    },
                                    {
                                        "BtcResultType",
                                        new[]
                                        {
                                            new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.NotEqual,
                                                Value = new Guid(
                                                    "96512bf1-81ed-4b61-a545-7d28f141ba2a") /*Закрито системою*/
                                            },
                                            new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.IsNotNull, Value = ""
                                            }
                                        }
                                    },
                                    {
                                        "BtcCallResult", new[]
                                        {
                                            new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.NotEqual,
                                                Value = "08626a17-c2dc-46a4-a7f7-768ff78a9210"
                                            }, //Не дзвонили
                                            new RightFilterOperand
                                            {
                                                ComparisonType = FilterComparisonType.IsNotNull, Value = ""
                                            }
                                        }
                                    },
                                    {
                                        "CreatedOn",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.GreaterOrEqual,
                                            Value = DateTime.Now.AddDays(-30)
                                        }
                                    }
                                }
                            }
                        },
                        {
                            "ThirdSubFilters",
                            new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.And,
                                Filters = new Dictionary<string, object>
                                {
                                    { "Contact", contactId },
                                    { "Lead.BtcLeadMainProduct", leadMainProductId },
                                    {
                                        "Lead.LeadType",
                                        new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f") /*Нові продажі*/
                                    },
                                    {
                                        "BtcResultType",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.IsNull, Value = ""
                                        }
                                    },
                                    {
                                        "BtcCallResult",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.IsNull, Value = ""
                                        }
                                    },
                                    {
                                        "CreatedOn",
                                        new RightFilterOperand
                                        {
                                            ComparisonType = FilterComparisonType.GreaterOrEqual,
                                            Value = DateTime.Now.AddDays(-30)
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        };
        var contactActivity = BtcEntityHelperBase.GetEntities(
                "Activity",
                mainActivityFilter,
                new List<string> {
                    "Id",
                    "Lead.LeadType",
                    "BtcResultType",
                    "BtcCallResult"
                },
                _userConnection,
                false,
                false)
            .FirstOrDefault();
        return contactActivity;
    }
}

public class BtcBackgroundSetLookupColumnValuesInLeadInfo
{
    public Guid LeadId { get; set; }
    public string[] EntityChangedColumnValues { get; set; }
}
