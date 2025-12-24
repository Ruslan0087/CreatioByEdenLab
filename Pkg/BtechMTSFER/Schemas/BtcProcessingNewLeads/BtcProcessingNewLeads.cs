using Btech.Base.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Terrasoft.Common;
using Terrasoft.Core.Entities;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using System.Data;
using Common.Logging;

public class BtcProcessingNewLeads
{
    private UserConnection UserConnection;
    public BtcProcessingNewLeads(UserConnection UserConnection)
    {
        this.UserConnection = UserConnection;
    }
    private bool useOldLogic = false;

    private static Dictionary<(Guid mainProductId, Guid contactJobId), int> _jobPriority = new Dictionary<(Guid mainProductId, Guid contactJobId), int>();
    private static Dictionary<(Guid mainProductTypeId, Guid marketingEventId), int> _eventPriority = new Dictionary<(Guid mainProductId, Guid contactJobId), int>();
    private static Dictionary<string, int> _productPriority = new Dictionary<string, int>();

    private int GetProductCoefficient(string campaignKey, UserConnection UserConnection)
    {
        var resultCacheValue = _productPriority;
        var result = 1;
        if (resultCacheValue == null || resultCacheValue.Count() == 0)
        {
            lock (_productPriority)
            {
                var select = new Select(UserConnection).Column("Id").Column("BtcProductCoefficient").Column("BtcProductCode").From("BtcProductsPriorityLeadLookup");
                int keyValue;
                string recordProductCode;
                using (var dbExecutor = UserConnection.EnsureDBConnection())
                {
                    using (var reader = select.ExecuteReader(dbExecutor))
                    {
                        while (reader.Read())
                        {
                            keyValue = reader.GetColumnValue<int>("BtcProductCoefficient");
                            recordProductCode = reader.GetColumnValue<string>("BtcProductCode");
                            if (!string.IsNullOrWhiteSpace(recordProductCode))
                            {
                                resultCacheValue[recordProductCode] = keyValue;
                            }
                        }
                    }
                }
                _productPriority = resultCacheValue;
            }
            try
            {
                lock (_productPriority)
                {
                    result = _productPriority[campaignKey];
                }
                return result;
            }
            catch (KeyNotFoundException)
            {
                return result;
            }
        }
        else
        {
            try
            {
                lock (_productPriority)
                {
                    result = _productPriority[campaignKey];
                }
                return result;
            }
            catch (KeyNotFoundException)
            {
                return result;
            }
        }
    }

    private int GetEventCoefficient(Guid mainProductTypeId, Guid marketingEventId, UserConnection UserConnection)
    {
        var resultCacheValue = _eventPriority;
        var result = 1;
        if (resultCacheValue == null || resultCacheValue.Count() == 0)
        {
            lock (_eventPriority)
            {
                var select = new Select(UserConnection).Column("Id").Column("BtcMainProductTypeId").Column("BtcMarketingEventId").Column("BtcRatio").From("BtcScoringEvent");
                int keyValue;
                Guid recordMainProductTypeId;
                Guid recordMarketingEventId;
                using (var dbExecutor = UserConnection.EnsureDBConnection())
                {
                    using (var reader = select.ExecuteReader(dbExecutor))
                    {
                        while (reader.Read())
                        {
                            keyValue = reader.GetColumnValue<int>("BtcRatio");
                            recordMainProductTypeId = reader.GetColumnValue<Guid>("BtcMainProductTypeId");
                            recordMarketingEventId = reader.GetColumnValue<Guid>("BtcMarketingEventId");
                            if (recordMainProductTypeId != default && recordMarketingEventId != default)
                            {
                                resultCacheValue[(recordMainProductTypeId, recordMarketingEventId)] = keyValue;
                            }
                        }
                    }
                }
                _eventPriority = resultCacheValue;
            }
            try
            {
                lock (_eventPriority)
                {
                    result = _eventPriority[(mainProductTypeId, marketingEventId)];
                }
                return result;
            }
            catch (KeyNotFoundException)
            {
                return result;
            }
        }
        else
        {
            try
            {
                lock (_eventPriority)
                {
                    result = _eventPriority[(mainProductTypeId, marketingEventId)];
                }
                return result;
            }
            catch (KeyNotFoundException)
            {
                return result;
            }
        }
    }

    private int GetJobCoefficient(Guid mainProductId, Guid contactJobId, UserConnection UserConnection)
    {
        /*10.03.2023 - вечірні доробки кешування*/
        var resultCacheValue = _jobPriority;
        var result = 1;
        if (resultCacheValue == null || resultCacheValue.Count() == 0)
        {
            lock (_jobPriority)
            {
                var select = new Select(UserConnection).Column("Id").Column("BtcMainProductId").Column("BtcTitleId").Column("BtcTitleCoefficient").From("BtcPositionScoringConditionsDetail");
                int keyValue;
                Guid recordMainProductId;
                Guid recordJobId;
                using (var dbExecutor = UserConnection.EnsureDBConnection())
                {
                    using (var reader = select.ExecuteReader(dbExecutor))
                    {
                        while (reader.Read())
                        {
                            keyValue = reader.GetColumnValue<int>("BtcTitleCoefficient");
                            recordMainProductId = reader.GetColumnValue<Guid>("BtcMainProductId");
                            recordJobId = reader.GetColumnValue<Guid>("BtcTitleId");
                            if (recordMainProductId != default && recordJobId != default)
                            {
                                resultCacheValue[(recordMainProductId, recordJobId)] = keyValue;
                            }
                        }
                    }
                }
                _jobPriority = resultCacheValue;
            }
            try
            {
                lock (_jobPriority)
                {
                    result = _jobPriority[(mainProductId, contactJobId)];
                }
                return result;
            }
            catch (KeyNotFoundException)
            {
                return result;
            }
        }
        else
        {
            try
            {
                lock (_jobPriority)
                {
                    result = _jobPriority[(mainProductId, contactJobId)];
                }
                return result;
            }
            catch (KeyNotFoundException)
            {
                return result;
            }
        }
    }

    private Dictionary<string, Guid> _mainProductType = new Dictionary<string, Guid>
    {
        {"Школа", new Guid("5e33103c-8abb-476e-9a00-f54db5597ab1")},
        {"Періодика", new Guid("631a9c25-d83b-4456-844b-fb508aba7e4a")},
        {"Семінари", new Guid("99992a76-e28b-49af-b796-1aa068842ed6")},
        {"Довідкові системи", new Guid("dfe7897c-8cf3-4544-9a8b-112070d572af")}
    };
    private Dictionary<string, Guid> _leadType = new Dictionary<string, Guid>
    {
        {"Дебіторська заборгованість", new Guid("3f9dca07-fcb9-41be-9e2d-ab365e4d1e68")},
        {"Нові продажі", new Guid("4eb933c2-d7bb-4711-8d57-3e59c2bcdc0f")},
        {"Продовження передплати", new Guid("79077f7f-dca2-4862-a869-171d66ba7751")}
    };
    private string[] _marketingEventsForPeriodicalsAndHelpSystems;
    private string[] _marketingEventsForSeminarAndSchoole;
    private Dictionary<string, Guid> _qualifyStatus = new Dictionary<string, Guid>
    {
        {"Потреба задоволена", new Guid("0a0808c5-5415-41f0-bea3-118cc3089959")},
        {"Дискваліфіковано", new Guid("128c3718-771a-4d1e-9035-6fa135ca5f70")},
        {"Зрощування", new Guid("14cfc644-e3ed-497e-8279-ed4319bb8093")},
        {"Закрито системою", new Guid("198a143b-354a-48d1-9347-d8a65cd05b43")},
        {"В роботі", new Guid("362eec9b-2666-4dab-a423-0a5200f89b59")},
        {"Потреба не задоволена", new Guid("51adc3ec-3503-4b10-a00b-8be3b0e11f08")},
        {"Гарячий", new Guid("7a90900b-53b5-4598-92b3-0aee90626c56")},
        {"Не пройшов кваліфікацію", new Guid("802f8fa9-259f-42a3-b886-82119d9ffabb")},
        {"Новий", new Guid("ceb70b3c-985f-4867-ae7c-88f9dd710688")},
        {"Кваліфікація", new Guid("d790a45d-03ff-4ddb-9dea-8087722c582c")}
    };
    private Dictionary<string, Guid> _leadDisqualifyReason = new Dictionary<string, Guid>
    {
        {"Школа: не пройшов по пріорітету", new Guid("01f717a1-51c5-497b-8d00-e19689517736") },
        {"Семінар: не пройшов по пріорітету", new Guid("a4ae05f6-60fa-443e-bf01-146e18ab9eb8")},
        {"Періодика: не пройшов по пріорітету", new Guid("23fa2787-d287-46bc-86d9-2a3eb37001a0")},
        {"Коефіцієнт посади < 0", new Guid("5c40db0f-3ed5-4d82-9a1b-65e9def245b0")},
        {"Є сформована активність на продовження передплати", new Guid("ecbeb5ea-9e67-464f-b2ee-1ed086387631")},
        {"Є підписка в поточному році", new Guid("df6d98f2-46cd-4789-bb4c-cb50db13381a")},
        {"Є відкрита активність з якою працює менеджер", new Guid("7c5923e2-8c8b-4cb3-99e4-d3137c1dba43")},
        {"Є активна підписка", new Guid("72943a35-6b0c-4c95-902c-f6602508fea7")},
        {"Довідкові системи: не пройшов по пріорітету", new Guid("3617fa85-7f59-4702-a0ad-f14d5697e2c2")},
        {"Дата проведення семінару ≤ дати подіі", new Guid("b57c1208-6cb8-4f99-866c-a79510f3aa3b")},
        {"Була активність з цим клієнтом за останні 30 днів", new Guid("f58a6095-3708-4031-9284-939baede5ba0")},
        {"Довідкові системи мають вищий пріорітет", new Guid("89062b16-33f2-47c7-b4eb-635b616eceab")},
        {"Контакт - співробітник", new Guid("77f9390a-264d-4b82-872a-d30948f7ff57")},
        {"Неіснуючий контакт", new Guid("c2b14562-7f9c-4fa7-be82-dd7daefa068f")},
        {"Немає головного продукта", new Guid("48b55355-15a1-4567-868a-10d3f29188e9")},
        {"Неіснуючий головний продукт", new Guid("bc309cd3-bd8d-4243-81db-f0e12555c1e2")},
        {"Невірна подія", new Guid("455702c1-5ebe-489c-9322-3b0c1e87fd11")},
        {"Семінари, неіснуюча версія продукта", new Guid("2d875368-57c5-436b-a026-35c7ac472f9d")}
    };
    private Dictionary<string, Guid> _allActivityResultType = new Dictionary<string, Guid>
    {
        {"Списання", new Guid("c1721827-ecc5-4637-a484-cc09dca77699") },
        {"Перенесення", new Guid("0d13cf3f-0a3b-4c12-9cdd-e5ea6114dab0")},
        {"Не додзвонилися", new Guid("0520845f-e5bb-4bad-a930-7e6335313ba5")},
        {"Замовлення", new Guid("1a4e5c0f-16fc-4c65-8b08-e71a7d4cc544")},
        {"Закриття", new Guid("2ae98f64-b671-438d-98b6-418caa34b38d")},
        {"Закрито системою", new Guid("96512bf1-81ed-4b61-a545-7d28f141ba2a")},
        {"Гарячий", new Guid("2f2dd2e2-9aeb-465c-962b-04687091a538")},
        {"Відмова", new Guid("13094e6d-5aa7-4fee-bf82-e38a724544d7")}
    };

    public virtual void FillEventArrays()
    {
        var allPeriodicalsAndHelpSystemsEvents = BtcEntityHelperBase.GetEntities("BtcCampaniaEventLook",
            new Dictionary<string, object>
            {
                {"BtcUseInPeriodicalsAndHelpSystems", true}
            }, UserConnection);
        _marketingEventsForPeriodicalsAndHelpSystems = allPeriodicalsAndHelpSystemsEvents.Select(x => x.GetTypedColumnValue<string>("BtcCampaniaEventId")).ToArray();

        var allSeminarAndSchooleEvents = BtcEntityHelperBase.GetEntities("BtcCampaniaEventLook",
            new Dictionary<string, object>
            {
                {"BtcUseInSeminarAndSchoole", true}
            }, UserConnection);
        _marketingEventsForSeminarAndSchoole = allSeminarAndSchooleEvents.Select(x => x.GetTypedColumnValue<string>("BtcCampaniaEventId")).ToArray();
    }

    public virtual async Task WorkWithLeads(/*10.03.23 порционная обработка*/List<Guid> contactsId, DateTime startDate, DateTime finishDate/*10.03.23*/)
    {
        FillEventArrays();
        var tasks = new List<Task>();
        var leadsByPeriodicalsAndHelpSystems =
            GetLeads(/*10.03.23 порционная обработка*/contactsId, startDate, finishDate/*10.03.23*/, _marketingEventsForPeriodicalsAndHelpSystems, _mainProductType["Періодика"], _leadType["Нові продажі"], _qualifyStatus["Кваліфікація"], UserConnection);
        leadsByPeriodicalsAndHelpSystems.AddRange(GetLeads(/*10.03.23 порционная обработка*/contactsId, startDate, finishDate/*10.03.23*/, _marketingEventsForPeriodicalsAndHelpSystems, _mainProductType["Довідкові системи"], _leadType["Нові продажі"], _qualifyStatus["Кваліфікація"], UserConnection));

        LogManager.GetLogger("Common").Info($"leadsByPeriodicalsAndHelpSystems.Count: {leadsByPeriodicalsAndHelpSystems.Count()}");

        if (leadsByPeriodicalsAndHelpSystems.Any())
        {
            tasks.Add(WorkWithPeriodicalAndHelpSystemsLeads(leadsByPeriodicalsAndHelpSystems));
        }
        var leadsBySeminar = GetLeads(/*10.03.23 порционная обработка*/contactsId, startDate, finishDate/*10.03.23*/, _marketingEventsForSeminarAndSchoole, _mainProductType["Семінари"], _leadType["Нові продажі"], _qualifyStatus["Кваліфікація"], UserConnection);

        LogManager.GetLogger("Common").Info($"leadsBySeminar.Count: {leadsBySeminar.Count()}");

        if (leadsBySeminar.Any())
        {
            tasks.Add(WorkWithSeminarLeads(leadsBySeminar));
        }
        var leadsBySchool = GetLeads(/*10.03.23 порционная обработка*/contactsId, startDate, finishDate/*10.03.23*/, _marketingEventsForSeminarAndSchoole, _mainProductType["Школа"], _leadType["Нові продажі"], _qualifyStatus["Кваліфікація"], UserConnection);

        LogManager.GetLogger("Common").Info($"leadsBySchool.Count: {leadsBySchool.Count()}");

        if (leadsBySchool.Any())
        {
            tasks.Add(WorkWithSchoolLeads(leadsBySchool));
        }
        await Task.WhenAll(tasks);
    }

    private Task WorkWithSchoolLeads(IEnumerable<Entity> leadsBySchool)
    {
        var leadsWhichNeedCheck = new Dictionary<Guid, bool>();
        foreach (var lead in leadsBySchool)
        {
            leadsWhichNeedCheck.Add(lead.PrimaryColumnValue, true);
        }
        foreach (var lead in leadsBySchool)
        {
            if (!leadsWhichNeedCheck[lead.PrimaryColumnValue])
            {
                continue;
            }
            var jobId = lead.GetTypedColumnValue<Guid>("JobId");
            var mainProductId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
            var contactId = lead.GetTypedColumnValue<Guid>("QualifiedContactId");
            var mainProductTypeId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId");
            var leadProductVersionId = lead.GetTypedColumnValue<Guid>("BtcProductVersionId");
            var eventDate = lead.GetTypedColumnValue<DateTime>("BtcEventDate");

            var jobProprity = GetJobCoefficient(mainProductId, jobId, UserConnection);
            lead.SetColumnValue("BtcJobCoefficient", jobProprity);
            if (jobProprity < 0)
            {
                SetValuesInDisqualLead(lead, _leadDisqualifyReason["Коефіцієнт посади < 0"]);
                continue;
            }
            if (useOldLogic)
            {
                var filterForUKD = new Dictionary<string, object>
                   {
                       {"BtcUcdContact", contactId},
                       {"BtcUKDStage", new RightGroupFilterOperand
                           {
                               LogicalOperation = LogicalOperationStrict.Or,
                               Filters = new Dictionary<string, object>
                               {
                                   { "BtcUKDStage", new RightFilterOperand[]
                                       {
                                           new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "42297a46-4e71-465f-8124-804f1a8d583d" },//Активний
	        							new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "00b00095-1bdf-45e2-8e6b-f54633f8d379" }//Переданий
	        						}
                                   }
                               }
                           }
                       },
                       {"BtcUcdProduct.BtcMainProduct2", mainProductId}
                   };
                var contactUKD = BtcEntityHelperBase.GetEntities("BtcLicenses", filterForUKD, UserConnection).Where(x => x.GetTypedColumnValue<DateTime>("CreatedOn") <= eventDate
                    && x.GetTypedColumnValue<DateTime>("CreatedOn") >= DateTime.Now.AddYears(-1));
                if (contactUKD.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є підписка в поточному році"]);
                    continue;
                }
                var currentDate = DateTime.Now.Date;
                var checkDate = new DateTime(currentDate.Year, currentDate.Month, 1, 0, 0, 1);
                var filterForActivity = new Dictionary<string, object>
                   {
                       {"Contact", contactId},
                       {"Lead.BtcLeadMainProduct", mainProductId},
                       {"Lead.LeadType", _leadType["Продовження передплати"]},
                       {"CreatedOn", new RightFilterOperand { ComparisonType = FilterComparisonType.Greater, Value = checkDate }}
                   };
                var contactActivity = BtcEntityHelperBase.GetEntities("Activity", filterForActivity, UserConnection);                                                                                                                 //BtcLogHelperBase.AddRecordLog("contactActivity.Count()", $"{contactActivity.Count()}", UserConnection);
                if (contactActivity.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є сформована активність на продовження передплати"]);
                    continue;
                }
                var filterForActivityNewSales = new Dictionary<string, object>
                   {
                       {"Contact", contactId},
                       {"Lead.BtcLeadMainProduct", mainProductId},
                       {"Lead.LeadType", _leadType["Нові продажі"]},
                       { "BtcResultType", new RightFilterOperand[]
                           {
                               new RightFilterOperand { ComparisonType = FilterComparisonType.NotEqual, Value = _allActivityResultType["Закрито системою"] },
                               new RightFilterOperand { ComparisonType = FilterComparisonType.IsNotNull, Value = "" }
                           }
                       },
                       { "BtcCallResult", new RightFilterOperand[]
                           {
                               new RightFilterOperand { ComparisonType = FilterComparisonType.NotEqual, Value = "08626a17-c2dc-46a4-a7f7-768ff78a9210" },//Не дзвонили
	        				new RightFilterOperand { ComparisonType = FilterComparisonType.IsNotNull, Value = "" }
                           }
                       },
                       { "CreatedOn", new RightFilterOperand { ComparisonType = FilterComparisonType.GreaterOrEqual, Value = DateTime.Now.AddDays(-30) }}
                   };
                var contactActivityNewSales = BtcEntityHelperBase.GetEntities("Activity", filterForActivityNewSales, UserConnection);

                if (contactActivityNewSales.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Була активність з цим клієнтом за останні 30 днів"]);
                    continue;
                }
                var filterForActivityNewSalesEmptyResult = new Dictionary<string, object>
                   {
                       {"Contact", contactId},
                       {"Lead.BtcLeadMainProduct", mainProductId},
                       {"Lead.LeadType", _leadType["Нові продажі"]},
                       {"BtcResultType", new RightFilterOperand { ComparisonType = FilterComparisonType.IsNull, Value = "" }},
                       {"BtcCallResult", new RightFilterOperand { ComparisonType = FilterComparisonType.IsNull, Value = "" }},
                       {"CreatedOn", new RightFilterOperand { ComparisonType = FilterComparisonType.GreaterOrEqual, Value = DateTime.Now.AddDays(-30) }}
                   };
                var contactActivityNewSalesThirtyDays = BtcEntityHelperBase.GetEntities("Activity", filterForActivityNewSalesEmptyResult, UserConnection);

                if (contactActivityNewSalesThirtyDays.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є відкрита активність з якою працює менеджер"]);
                    continue;
                }
            }
            var contactLeads = leadsBySchool.Where(x => x.GetTypedColumnValue<Guid>("QualifiedContactId") == contactId
                && x.GetTypedColumnValue<Guid>("BtcLeadMainProductId") == mainProductId
                && GetJobCoefficient(x.GetTypedColumnValue<Guid>("BtcLeadMainProductId"), x.GetTypedColumnValue<Guid>("JobId"), UserConnection) > 0);
            if (contactLeads.Count() == 1)
            {
                lead.SetColumnValue("QualifyStatusId", _qualifyStatus["Новий"]);
                lead.SetColumnValue("QualificationPassed", true);
                lead.UseAdminRights = false;
                lead.Save(false);
                continue;
            }
            else
            {
                SearchMaxPriorityLead(contactLeads, ref leadsWhichNeedCheck, _leadDisqualifyReason["Школа: не пройшов по пріорітету"]);
            }
        }

        return Task.CompletedTask;
    }

    private Task WorkWithSeminarLeads(IEnumerable<Entity> leadsBySeminar)
    {
        var leadsWhichNeedCheck = new Dictionary<Guid, bool>();

        foreach (var lead in leadsBySeminar)
        {
            leadsWhichNeedCheck.Add(lead.PrimaryColumnValue, true);
        }

        foreach (var lead in leadsBySeminar)
        {
            if (!leadsWhichNeedCheck[lead.PrimaryColumnValue])
            {
                continue;
            }

            var jobId = lead.GetTypedColumnValue<Guid>("JobId");
            var mainProductId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
            var contactId = lead.GetTypedColumnValue<Guid>("QualifiedContactId");
            var mainProductTypeId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId");
            var leadProductVersionId = lead.GetTypedColumnValue<Guid>("BtcProductVersionId");
            var eventDate = lead.GetTypedColumnValue<DateTime>("BtcEventDate");
            var jobProprity = GetJobCoefficient(mainProductId, jobId, UserConnection);

            lead.SetColumnValue("BtcJobCoefficient", jobProprity);
            if (jobProprity < 0)
            {
                SetValuesInDisqualLead(lead, _leadDisqualifyReason["Коефіцієнт посади < 0"]);
                continue;
            }
            if (useOldLogic)
            {

                var filterForUKD = new Dictionary<string, object>
                    {
                        {"BtcUcdContact", contactId},
                        {"BtcUKDStage", new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.Or,
                                Filters = new Dictionary<string, object>
                                {
                                    { "BtcUKDStage", new RightFilterOperand[]
                                        {
                                            new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "42297a46-4e71-465f-8124-804f1a8d583d" },//Активний
		        							new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "00b00095-1bdf-45e2-8e6b-f54633f8d379" }//Переданий
		        						}
                                    }
                                }
                            }
                        },
                        {"BtcUcdProduct.BtcMainProduct2", mainProductId},
                        {"BtcUcdProduct", leadProductVersionId}
                    };

                var contactUKD = BtcEntityHelperBase.GetEntities("BtcLicenses", filterForUKD, UserConnection);
                if (contactUKD.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є підписка в поточному році"]);
                    continue;
                }

                var leadProductVersionEntity = BtcEntityHelperBase.GetEntity("Product", leadProductVersionId, UserConnection);
                if (leadProductVersionEntity != null)
                {
                    var seminarDate = leadProductVersionEntity.GetTypedColumnValue<DateTime>("BtcSeminarDate");
                    if (seminarDate <= eventDate)
                    {
                        SetValuesInDisqualLead(lead, _leadDisqualifyReason["Дата проведення семінару ≤ дати подіі"]);
                        continue;
                    }
                }
                var filterForActivity = new Dictionary<string, object>
                    {
                        {"Contact", contactId},
                        {"Lead.BtcLeadMainProduct", mainProductId},
                        {"Lead.LeadType", _leadType["Продовження передплати"]}
                    };

                var currentDate = DateTime.Now.Date;
                var checkDate = new DateTime(currentDate.Year, currentDate.Month, 1, 0, 0, 1);

                var contactActivity = BtcEntityHelperBase.GetEntities("Activity", filterForActivity, UserConnection).Where(x => x.GetTypedColumnValue<DateTime>("CreatedOn") > checkDate);
                if (contactActivity.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є сформована активність на продовження передплати"]);
                    continue;
                }

                var filterForActivityNewSales = new Dictionary<string, object>
                {
                    {"Contact", contactId},
                    {"Lead.BtcLeadMainProduct", mainProductId},
                    {"Lead.LeadType", _leadType["Нові продажі"]},
                    {"BtcResultType", new RightFilterOperand { ComparisonType = FilterComparisonType.IsNull, Value = "" }},
                    {"BtcCallResult", new RightFilterOperand { ComparisonType = FilterComparisonType.IsNull, Value = "" }}
                };

                var contactActivityNewSales = BtcEntityHelperBase.GetEntities("Activity", filterForActivityNewSales, UserConnection);
                if (contactActivityNewSales.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є відкрита активність з якою працює менеджер"]);
                    continue;
                }
            }
            var contactLeads = leadsBySeminar.Where(x => x.GetTypedColumnValue<Guid>("QualifiedContactId") == contactId
                && x.GetTypedColumnValue<Guid>("BtcLeadMainProductId") == mainProductId
                && x.GetTypedColumnValue<DateTime>("BtcProductVersion_BtcSeminarDate") >= eventDate
                && GetJobCoefficient(x.GetTypedColumnValue<Guid>("BtcLeadMainProductId"), x.GetTypedColumnValue<Guid>("JobId"), UserConnection) > 0);
            if (contactLeads.Count() == 1)
            {
                lead.SetColumnValue("QualifyStatusId", _qualifyStatus["Новий"]);
                lead.SetColumnValue("QualificationPassed", true);
                lead.UseAdminRights = false;
                lead.Save(false);
                continue;
            }
            else
            {
                SearchMaxPriorityLead(contactLeads, ref leadsWhichNeedCheck, _leadDisqualifyReason["Семінар: не пройшов по пріорітету"]);
            }
        }

        return Task.CompletedTask;
    }

    public Task WorkWithPeriodicalAndHelpSystemsLeads(IEnumerable<Entity> leadsByPeriodicalsAndHelpSystems)
    {
        var leadsWhichNeedCheck = new Dictionary<Guid, bool>();
        foreach (var lead in leadsByPeriodicalsAndHelpSystems)
        {
            leadsWhichNeedCheck.Add(lead.PrimaryColumnValue, true);
        }

        foreach (var lead in leadsByPeriodicalsAndHelpSystems)
        {
            if (!leadsWhichNeedCheck[lead.PrimaryColumnValue] || lead.GetTypedColumnValue<Guid>("QualifyStatusId") != _qualifyStatus["Кваліфікація"])
            {
                continue;
            }
            var jobId = lead.GetTypedColumnValue<Guid>("JobId");
            var mainProductId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
            var contactId = lead.GetTypedColumnValue<Guid>("QualifiedContactId");
            var mainProductTypeId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId");
            var filter = new Dictionary<string, Guid>
            {
                { "BtcMainProduct", mainProductId },
                { "BtcTitle", jobId }
            };
            var jobProprity = GetJobCoefficient(mainProductId, jobId, UserConnection);

            lead.SetColumnValue("BtcJobCoefficient", jobProprity);
            if (jobProprity < 0)
            {
                SetValuesInDisqualLead(lead, _leadDisqualifyReason["Коефіцієнт посади < 0"]);
                continue;
            }
            if (useOldLogic)
            {
                var filterForUKD = new Dictionary<string, object>
                    {
                        {"BtcUcdContact", contactId},
                        {"BtcUKDStage", new RightGroupFilterOperand
                            {
                                LogicalOperation = LogicalOperationStrict.Or,
                                Filters = new Dictionary<string, object>
                                {
                                    { "BtcUKDStage", new RightFilterOperand[]
                                        {
                                            new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "42297a46-4e71-465f-8124-804f1a8d583d" },//Активний
	            							new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "00b00095-1bdf-45e2-8e6b-f54633f8d379" }//Переданий
	            						}
                                    }
                                }
                            }
                        },
                        {"BtcUcdProduct.BtcMainProduct2.BtcMainProductType", new RightGroupFilterOperand
                        {
                            LogicalOperation = LogicalOperationStrict.Or,
                            Filters = new Dictionary<string, object>
                            {
                                { "BtcUcdProduct.BtcMainProduct2.BtcMainProductType", new RightFilterOperand[]
                                    {
                                        new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "dfe7897c-8cf3-4544-9a8b-112070d572af" },//Довідкові системи
	            						new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "631a9c25-d83b-4456-844b-fb508aba7e4a" } //Періодика
	            					}
                                }
                            }
                        }},
                        {"BtcFinshDate", new RightFilterOperand { ComparisonType = FilterComparisonType.Greater, Value = lead.GetTypedColumnValue<DateTime>("BtcEventDate") }}
                    };

                var contactUKD = BtcEntityHelperBase.GetEntities("BtcLicenses", filterForUKD, UserConnection);
                if (contactUKD.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є активна підписка"]);
                    continue;
                }

                var filterForActivity = new Dictionary<string, object>
                    {
                        {"Contact", contactId},
                        {"Lead.BtcLeadMainProductType", new RightGroupFilterOperand
                        {
                            LogicalOperation = LogicalOperationStrict.Or,
                            Filters = new Dictionary<string, object>
                            {
                                { "Lead.BtcLeadMainProductType", new RightFilterOperand[]
                                    {
                                        new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "dfe7897c-8cf3-4544-9a8b-112070d572af" },//Довідкові системи
	            						new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "631a9c25-d83b-4456-844b-fb508aba7e4a" } //Періодика
	            					}
                                }
                            }
                        }},
                        {"Lead.LeadType", _leadType["Продовження передплати"]}
                    };

                var currentDate = DateTime.Now.Date;
                var checkDate = new DateTime(currentDate.Year, currentDate.Month, 1, 0, 0, 1);

                var contactActivity = BtcEntityHelperBase.GetEntities("Activity", filterForActivity, UserConnection).Where(x => x.GetTypedColumnValue<DateTime>("CreatedOn") > checkDate);
                if (contactActivity.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є сформована активність на продовження передплати"]);
                    continue;
                }

                var filterForActivityNewSales = new Dictionary<string, object>
                    {
                        {"Contact", contactId},
                        {"Lead.BtcLeadMainProductType", new RightGroupFilterOperand
                        {
                            LogicalOperation = LogicalOperationStrict.Or,
                            Filters = new Dictionary<string, object>
                            {
                                { "Lead.BtcLeadMainProductType", new RightFilterOperand[]
                                    {
                                        new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "dfe7897c-8cf3-4544-9a8b-112070d572af" },//Довідкові системи
	            						new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "631a9c25-d83b-4456-844b-fb508aba7e4a" } //Періодика
	            					}
                                }
                            }
                        }},
                        {"Lead.LeadType", _leadType["Нові продажі"]},
                        {"BtcResultType", new RightFilterOperand[]
                            {
                                new RightFilterOperand { ComparisonType = FilterComparisonType.NotEqual, Value = _allActivityResultType["Закрито системою"]},
                                new RightFilterOperand { ComparisonType = FilterComparisonType.IsNotNull, Value = ""}
                            }
                        },
                        {"BtcCallResult", new RightFilterOperand[]
                            {
                                new RightFilterOperand { ComparisonType = FilterComparisonType.NotEqual, Value = new Guid("08626a17-c2dc-46a4-a7f7-768ff78a9210")},//Не дзвонили
	            				new RightFilterOperand { ComparisonType = FilterComparisonType.IsNotNull, Value = ""}
                            }
                        },
                        {"CreatedOn", new RightFilterOperand { ComparisonType = FilterComparisonType.GreaterOrEqual, Value = DateTime.Now.AddDays(-30)}}
                    };

                var contactActivityNewSales = BtcEntityHelperBase.GetEntities("Activity", filterForActivityNewSales, UserConnection);
                if (contactActivityNewSales.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Була активність з цим клієнтом за останні 30 днів"]);
                    continue;
                }

                var filterForActivityNewSalesThirtyDays = new Dictionary<string, object>
                    {
                        {"Contact", contactId},
                        {"Lead.BtcLeadMainProductType", new RightGroupFilterOperand
                        {
                            LogicalOperation = LogicalOperationStrict.Or,
                            Filters = new Dictionary<string, object>
                            {
                                { "Lead.BtcLeadMainProductType", new RightFilterOperand[]
                                    {
                                        new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "dfe7897c-8cf3-4544-9a8b-112070d572af" },//Довідкові системи
	            						new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "631a9c25-d83b-4456-844b-fb508aba7e4a" } //Періодика
	            					}
                                }
                            }
                        }},
                        {"Lead.LeadType", _leadType["Нові продажі"]},
                        {"BtcResultType",  new RightFilterOperand { ComparisonType = FilterComparisonType.IsNull, Value = "" }},
                        {"BtcCallResult",  new RightFilterOperand { ComparisonType = FilterComparisonType.IsNull, Value = "" }},
                        {"CreatedOn", new RightFilterOperand { ComparisonType = FilterComparisonType.GreaterOrEqual, Value = DateTime.Now.AddDays(-30)}}
                    };

                var contactActivityNewSalesThirtyDays = BtcEntityHelperBase.GetEntities("Activity", filterForActivityNewSalesThirtyDays, UserConnection);
                if (contactActivityNewSalesThirtyDays.Count() > 0)
                {
                    SetValuesInDisqualLead(lead, _leadDisqualifyReason["Є відкрита активність з якою працює менеджер"]);
                    continue;
                }
            }
            var contactLeads = leadsByPeriodicalsAndHelpSystems.Where(x => x.GetTypedColumnValue<Guid>("QualifiedContactId") == contactId
                && GetJobCoefficient(x.GetTypedColumnValue<Guid>("BtcLeadMainProductId"), x.GetTypedColumnValue<Guid>("JobId"), UserConnection) > 0).ToList();
            if (contactLeads.Count() == 1)
            {
                lead.SetColumnValue("QualifyStatusId", _qualifyStatus["Новий"]);
                lead.SetColumnValue("QualificationPassed", true);
                lead.UseAdminRights = false;
                lead.Save(false);
                continue;
            }
            else if (contactLeads.Count() > 1)
            {
                var contactInfoSystemLeads = contactLeads.Where(x => x.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId") == _mainProductType["Довідкові системи"]);
                if (contactInfoSystemLeads.Count() == 1)
                {
                    contactInfoSystemLeads.First().SetColumnValue("QualifyStatusId", _qualifyStatus["Новий"]);
                    contactInfoSystemLeads.First().SetColumnValue("QualificationPassed", true);
                    contactInfoSystemLeads.First().UseAdminRights = false;
                    contactInfoSystemLeads.First().Save(false);
                    SetValuesInDisqualLeads(contactLeads, _leadDisqualifyReason["Довідкові системи мають вищий пріорітет"], contactInfoSystemLeads.First().PrimaryColumnValue);
                    continue;
                }
                else if (contactInfoSystemLeads.Count() > 1)
                {
                    SearchMaxPriorityLead(contactInfoSystemLeads, ref leadsWhichNeedCheck, _leadDisqualifyReason["Довідкові системи: не пройшов по пріорітету"]);
                    if (contactLeads.Count() != contactInfoSystemLeads.Count())
                    {
                        var contactPeriodicalLeads = contactLeads.Where(x => x.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId") == _mainProductType["Періодика"]);
                        SetValuesInDisqualLeads(contactPeriodicalLeads, _leadDisqualifyReason["Довідкові системи мають вищий пріорітет"]);
                    }
                }
                else
                {
                    SearchMaxPriorityLead(contactLeads, ref leadsWhichNeedCheck, _leadDisqualifyReason["Періодика: не пройшов по пріорітету"]);
                }
            }
        }

        return Task.CompletedTask;
    }

    private void SearchMaxPriorityLead(IEnumerable<Entity> leads, ref Dictionary<Guid, bool> leadsWhichNeedCheck, Guid leadDisqualifyReason)
    {
        var priority = new (Guid, int)[leads.Count()];
        var count = 0;
        foreach (var lead in leads)
        {
            var priorityValue = CalculateLeadPriority(lead, leadDisqualifyReason);
            priority[count].Item1 = lead.PrimaryColumnValue;
            priority[count].Item2 = priorityValue;
            leadsWhichNeedCheck[lead.PrimaryColumnValue] = false;
            count++;
        }
        if (priority.Count() > 0)
        {
            var topPriorityLead = leads.Where(x => x.PrimaryColumnValue == priority.OrderByDescending(y => y.Item2).First().Item1).FirstOrDefault();
            var lowPriorityLeads = leads.Where(x => x.PrimaryColumnValue != topPriorityLead.PrimaryColumnValue).ToList();
            if (topPriorityLead != null)
            {
                topPriorityLead.SetColumnValue("QualifyStatusId", _qualifyStatus["Новий"]);
                topPriorityLead.SetColumnValue("QualificationPassed", true);
                topPriorityLead.UseAdminRights = false;
                topPriorityLead.Save(false);
            }
            SetValuesInDisqualLeads(lowPriorityLeads, leadDisqualifyReason);
        }
    }

    private int CalculateLeadPriority(Entity lead, Guid leadDisqualifyReason)
    {
        var contactLeadMainProductId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductId");
        var contactLeadJobId = lead.GetTypedColumnValue<Guid>("JobId");

        var contactLeadMarketingEventId = lead.GetTypedColumnValue<Guid>("BtcMarketingEventId");
        var contactLeadMainProductTypeId = lead.GetTypedColumnValue<Guid>("BtcLeadMainProductTypeId");

        var mainProductCode = lead.GetTypedColumnValue<string>("BtcMainProductCode");

        var jobPriority = GetJobCoefficient(contactLeadMainProductId, contactLeadJobId, UserConnection);
        var eventPriority = GetEventCoefficient(contactLeadMainProductTypeId, contactLeadMarketingEventId, UserConnection);
        var productPriority = GetProductCoefficient(mainProductCode, UserConnection);
        var priorityValue = jobPriority * eventPriority * productPriority;
        lead.SetColumnValue("BtcJobCoefficient", jobPriority);
        lead.SetColumnValue("BtcEventCoefficient", eventPriority);
        lead.SetColumnValue("BtcProductCoeffLeadPriority", productPriority);
        lead.SetColumnValue("BtcPriority", priorityValue);
        return priorityValue;
    }

    private void SetValuesInDisqualLead(Entity lead, Guid leadDisqualifyReason)
    {
        lead.SetColumnValue("QualifyStatusId", _qualifyStatus["Не пройшов кваліфікацію"]);
        lead.SetColumnValue("LeadDisqualifyReasonId", leadDisqualifyReason);
        lead.UseAdminRights = false;
        lead.Save(false);
    }

    private void SetValuesInDisqualLeads(IEnumerable<Entity> leads, Guid leadDisqualifyReason, Guid notExcludedLead = default(Guid))
    {
        foreach (var disqualLead in leads)
        {
            if (disqualLead.PrimaryColumnValue != notExcludedLead)
            {
                SetValuesInDisqualLead(disqualLead, leadDisqualifyReason);
            }
        }

    }

    private List<Entity> GetLeads(/*10.03.23 порционная обработка*/ IEnumerable<Guid> contactsId, DateTime startDate, DateTime finishDate,/*10.03.23*/string[] marketingEvents,
        Guid mainProductTypes, Guid leadType, Guid qualifyStatus, UserConnection UserConnection)
    {
        var filter = new Dictionary<string, object>();
        var contactsFilter = new Btech.Entities.RightFilterOperand[contactsId.Count()];
        var count = 0;
        foreach (var Id in contactsId)
        {
            contactsFilter[count] = new Btech.Entities.RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = Id };
            count++;
        }

        var rightGroupFilterOperand = new Btech.Entities.RightGroupFilterOperand
        {
            LogicalOperation = LogicalOperationStrict.Or,
            Filters = new Dictionary<string, object>
            {
                { "QualifiedContact", contactsFilter }
            }
        };
        filter.Add("QualifiedContact", rightGroupFilterOperand);
        /*10.03.23*/
        filter.Add("BtcLeadMainProductType", mainProductTypes);
        filter.Add("LeadType", leadType);
        filter.Add("QualifyStatus", qualifyStatus);
        filter.Add("CreatedOn", new Btech.Entities.RightFilterOperand[]
        {
                new Btech.Entities.RightFilterOperand { ComparisonType = FilterComparisonType.GreaterOrEqual, Value = startDate },
                new Btech.Entities.RightFilterOperand { ComparisonType = FilterComparisonType.LessOrEqual, Value = finishDate }}
        );
        filter.Add("BtcMarketingEvent", new Btech.Entities.RightFilterOperand { ComparisonType = FilterComparisonType.IsNotNull, Value = "" });
        var mainSelection = Btech.Entities.BtcEntityHelper.GetEntityListPaged(UserConnection, "Lead", filter, new List<string> { "BtcProductVersion.BtcSeminarDate" }, 1000);
        var resultCollection = mainSelection.Where(x => marketingEvents.Contains(x.GetTypedColumnValue<string>("BtcCampaniaEventId"))).ToList();
        var disqualLeadCollection = mainSelection.Where(x => !marketingEvents.Contains(x.GetTypedColumnValue<string>("BtcCampaniaEventId"))).ToList();
        foreach (var disqualLead in disqualLeadCollection)
        {
            SetValuesInDisqualLead(disqualLead, _leadDisqualifyReason["Невірна подія"]);
        }
        return resultCollection;
    }

}
