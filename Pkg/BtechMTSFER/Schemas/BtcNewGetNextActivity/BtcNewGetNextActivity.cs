using Btech.Base.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.Entities;

public class BtcNewGetNextActivity
{
    private readonly UserConnection _userConnection;
    private DateTime _dateNow;
    private Guid _userId;
    private Guid _userContactId;

    public BtcNewGetNextActivity(UserConnection userConnection)
    {
        _userConnection = userConnection;
    }

    private readonly Dictionary<string, Guid> _campaignPriority = new Dictionary<string, Guid>
    {
        {"Високий", new Guid("66768e19-aa4d-41bf-a111-7188ba408966")},
        {"Середній", new Guid("a0fb652c-4eb2-4567-87a3-772b6f2124e9")},
        {"Низький", new Guid("bd4bca51-8654-4888-9bf8-7252b13f33fc")}
    };

    public bool SearchChimeActivity()
    {
        var chimeActivityEntity = BtcEntityHelperBase.GetEntities(
                "Activity",
                new Dictionary<string, object>
                {
                    {"Owner", _userContactId},
                    {"BtcResultType", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                    {"BtcCallResult", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                    {"ApplicationStartDateFilterGroup", new RightGroupFilterOperand
                        {
                            LogicalOperation = LogicalOperationStrict.And,
                            Filters = new Dictionary<string, object>
                            {
                                {"StartDate", new[]{
                                    new RightFilterOperand {ComparisonType = FilterComparisonType.LessOrEqual,Value = _dateNow.AddMinutes(5)},
                                    new RightFilterOperand {ComparisonType = FilterComparisonType.GreaterOrEqual,Value = _dateNow}}
                                }
                            }
                        }
                    },
                    {"BtcActivityKind", new Guid("69fb6777-dd28-479a-a344-403683955bad")},//Chime
                    {"ActivityCategory", new object[] { "e52bd583-7825-e011-8165-00155d043204", "03df85bf-6b19-4dea-8463-d5d49b80bb28" }},//Call1, Call2
                    {"BtcIssuedManager", false},
                    {"BtcIsArchival", false}
                },
                new List<string>
                {
                    "Id", "StartDate", "CreatedOn",
                    "Lead.BtcLeadCampaign.BtcStartHour", "Lead.BtcLeadCampaign.BtcStartMinutes",
                    "Lead.BtcLeadCampaign.BtcFinishHour", "Lead.BtcLeadCampaign.BtcFinishMinutes"
                },
                _userConnection,
                addAllSchemaColumns:false)
            .Where(x => DateTime.Today.AddHours(x.GetTypedColumnValue<int>("Lead_BtcLeadCampaign_BtcStartHour"))
                    .AddMinutes(x.GetTypedColumnValue<int>("Lead_BtcLeadCampaign_BtcStartMinutes")) <= _dateNow &&
                DateTime.Today.AddHours(x.GetTypedColumnValue<int>("Lead_BtcLeadCampaign_BtcFinishHour"))
                    .AddMinutes(x.GetTypedColumnValue<int>("Lead_BtcLeadCampaign_BtcFinishMinutes")) >= _dateNow)
            .OrderBy(x => x.GetTypedColumnValue<DateTime>("StartDate"))
            .ThenBy(x => x.GetTypedColumnValue<DateTime>("CreatedOn"))
            .FirstOrDefault();

        if (chimeActivityEntity is null)
        {
            return false;
        }

        UpdateSalesDepartmentSellerCurrentActivity(chimeActivityEntity.PrimaryColumnValue);
        chimeActivityEntity = BtcEntityHelperBase.GetEntity("Activity", chimeActivityEntity.PrimaryColumnValue, _userConnection);
        SetActivityRightLevel(chimeActivityEntity, _userId, _userContactId);
        return true;
    }

    public bool SearchOldChimeActivity()
    {
        var oldChimeActivityEntity = BtcEntityHelperBase.GetEntities(
                "Activity",
                new Dictionary<string, object>
                {
                     {"Owner", _userContactId},
                     {"BtcResultType", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                     {"BtcCallResult", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                     {"ApplicationStartDateFilterGroup", new RightGroupFilterOperand
                     {
                         LogicalOperation = LogicalOperationStrict.And,
                         Filters = new Dictionary<string, object>
                         {
                             {"StartDate", new RightFilterOperand {ComparisonType = FilterComparisonType.LessOrEqual, Value = DateTime.Now}}}
                         }
                     },
                     {"BtcActivityKind", new Guid("69fb6777-dd28-479a-a344-403683955bad")},//Chime
                     {"ActivityCategory", new object[] { "e52bd583-7825-e011-8165-00155d043204", "03df85bf-6b19-4dea-8463-d5d49b80bb28" }},//Call1, Call2
                     {"BtcIssuedManager", false},
                     {"BtcIsArchival", false}
                },
                new List<string> {
                    "Id", "StartDate", "CreatedOn",
                    "Lead.BtcLeadCampaign.BtcStartHour","Lead.BtcLeadCampaign.BtcStartMinutes",
                    "Lead.BtcLeadCampaign.BtcFinishHour", "Lead.BtcLeadCampaign.BtcFinishMinutes"
                },
                _userConnection,
                addAllSchemaColumns: false)
            .Where(x => DateTime.Today.AddHours(x.GetTypedColumnValue<int>("Lead_BtcLeadCampaign_BtcStartHour"))
                    .AddMinutes(x.GetTypedColumnValue<int>("Lead_BtcLeadCampaign_BtcStartMinutes")) <= _dateNow &&
                DateTime.Today.AddHours(x.GetTypedColumnValue<int>("Lead_BtcLeadCampaign_BtcFinishHour"))
                    .AddMinutes(x.GetTypedColumnValue<int>("Lead_BtcLeadCampaign_BtcFinishMinutes")) >= _dateNow)
            .OrderByDescending(x => x.GetTypedColumnValue<DateTime>("StartDate"))
            .ThenBy(x => x.GetTypedColumnValue<DateTime>("CreatedOn"))
            .FirstOrDefault();

        if (oldChimeActivityEntity is null)
        {
            return false;
        }

        UpdateSalesDepartmentSellerCurrentActivity(oldChimeActivityEntity.PrimaryColumnValue);
        oldChimeActivityEntity = BtcEntityHelperBase.GetEntity("Activity", oldChimeActivityEntity.PrimaryColumnValue, _userConnection);
        SetActivityRightLevel(oldChimeActivityEntity, _userId, _userContactId);
        return true;
    }

    public bool SearchPreparedActivity()
    {
        var preparedActivityEntity = BtcEntityHelperBase.GetLastEntity(
            "Activity",
            new Dictionary<string, object>
            {
                 {"Owner", _userContactId},
                 {"BtcResultType", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                 {"BtcCallResult", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                 {"BtcIsPrepared", true}
            },
            new List<string>(),
            _userConnection);
        if (preparedActivityEntity is null)
        {
            return false;
        }

        UpdateSalesDepartmentSellerCurrentActivity(preparedActivityEntity.PrimaryColumnValue);
        SetActivityRightLevel(preparedActivityEntity, _userId, _userContactId);
        return true;
    }

    public bool SearchActivityInCampaign(bool isPreparation)
    {
        var managersInCampaign = BtcExpertusCacheStore.GetManagerInActiveCampain(_userConnection)
            .Where(x => x.ManagerId == _userContactId)
            .ToList();
        if (managersInCampaign.Count == 0)
        {
            PopupNotification("Для вас немає активних кампаній", _userId);
            return false;
        }
        else
        {
            var campaignInWorkTime = managersInCampaign.
                Where(x => DateTime.Today.AddHours(x.CampaignStartHour).AddMinutes(x.CampaignStartMinutes) <= _dateNow
            && DateTime.Today.AddHours(x.CampaignFinishHour).AddMinutes(x.CampaignFinishMinutes) >= _dateNow).ToList();
            if (campaignInWorkTime.Count == 0)
            {
                var campaignWorkTimeName = "Неможливо видати лід поза робочим часом по кампанiям: ";
                foreach (var campaign in managersInCampaign)
                {
                    var campaignName = campaign.CampaignName;
                    campaignWorkTimeName += campaignName + ". ";
                }
                PopupNotification(campaignWorkTimeName, _userId);
                return false;
            }
            var campaignsArray = new HashSet<ManagerInCampain>();
            for (var i = 0; i < campaignInWorkTime.Count; i++)
            {
                var activityInCampaignCountFilter = new Dictionary<string, object>
                {
                    {"BtcResultType", new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                    {"BtcCallResult", new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                    {"Lead.BtcLeadCampaign", new Btech.Entities.RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = campaignInWorkTime[i].CampaignId } },
                    {"ApplicationOwnerFilterGroup", new Btech.Entities.RightGroupFilterOperand
                    {
                         LogicalOperation = LogicalOperationStrict.Or,
                         Filters = new Dictionary<string, object>
                         {
                             {"Owner", new[]{
                                 new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""},
                                 new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.Equal,Value = _userContactId}}
                             },
                         }
                    }},
                    {"BtcActivityKind", new Guid("d0105919-2301-4838-affa-666b21c69714")},//New
                    {"ActivityCategory", new object[] { "e52bd583-7825-e011-8165-00155d043204", "03df85bf-6b19-4dea-8463-d5d49b80bb28" }},//Call1, Call2
                    {"Lead.QualifyStatus", new Guid("ceb70b3c-985f-4867-ae7c-88f9dd710688")},
                    {"BtcIssuedManager", false }
                };
                var query = new EntitySchemaQuery(_userConnection.EntitySchemaManager, "Activity");
                var columnCount = query.AddColumn(query.CreateAggregationFunction(AggregationTypeStrict.Count, "Id")).Name;
                Btech.Entities.BtcEntityHelper.SetFilters(query, activityInCampaignCountFilter);
                var countEntity = query.GetEntityCollection(_userConnection)[0];
                var count = countEntity?.GetTypedColumnValue<int>(columnCount) ?? 0;
                if (count > 0)
                {
                    campaignsArray.Add(campaignInWorkTime[i]);
                }
            }
            if (campaignsArray.Count == 0 && !isPreparation)
            {
                var campaignNames = "";
                foreach (var campaign in campaignInWorkTime)
                {
                    var campaignName = campaign.CampaignName;
                    campaignNames += campaignName + ". ";
                }
                var message = "Вільні ліди в Кампаніях:" + campaignNames + " - закінчилися.";
                PopupNotification(message, _userId);
                return false;
            }
            if(campaignsArray.Count == 0 && isPreparation)
            {
                return false;
            }
            var highPriority = SearchFreeLeadInCampaignPriority(campaignsArray, _campaignPriority["Високий"], isPreparation);

            if (highPriority) return true;
            var averagePriority = SearchFreeLeadInCampaignPriority(campaignsArray, _campaignPriority["Середній"], isPreparation);
            if (averagePriority) return true;
            var minPriority = SearchFreeLeadInCampaignPriority(campaignsArray, _campaignPriority["Низький"], isPreparation);
            if (minPriority)
            {
                return true;
            }

            if(!isPreparation)
            {
                var message = "Для вас немає активних кампаній з лідами.";
                PopupNotification(message, _userId);
                return false;
            }

            return false;
        }
    }

    public void SearchActivity()
    {
        var preparedSearchActivity = (bool)SysSettings.GetValue(_userConnection, "BtcSearchActivityPrepared");

        _dateNow = _userConnection.CurrentUser.GetCurrentDateTime();
        _userId = _userConnection.CurrentUser.Id;
        _userContactId = _userConnection.CurrentUser.ContactId;

        var currentActivityEntity = BtcEntityHelperBase.GetLastEntity(
            "Activity",
            new Dictionary<string, object>
            {
                 {"Owner", _userContactId},
                 {"BtcResultType", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                 {"BtcCallResult", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
                 {"ActivityCategory", new object[] { "e52bd583-7825-e011-8165-00155d043204", "03df85bf-6b19-4dea-8463-d5d49b80bb28" }},//Call1, Call2
                 {"BtcIssuedManager", true}
            },
            new List<string> { "Id" },
            _userConnection,
            false,
            false);
        if (currentActivityEntity != null)
        {
            UpdateSalesDepartmentSellerCurrentActivity(currentActivityEntity.PrimaryColumnValue);
            PopupNotification("Завершіть роботу з попередньою активністю, що взята в роботу.", _userId);
            return;
        }
        if(SearchChimeActivity())
        {
            return;
        }
        if(SearchOldChimeActivity())
        {
            return;
        }
        if(preparedSearchActivity)
        {
            if(SearchPreparedActivity())
            {
                PreparationNextActivity();
                return;
            }
        }
        if(SearchActivityInCampaign(false) && preparedSearchActivity)
        {
            PreparationNextActivity();
        }
    }

    public void PreparationNextActivity()
    {
        _ = SearchActivityInCampaign(true);
    }

    public bool SearchFreeLeadInCampaignPriority(HashSet<ManagerInCampain> managerCampaignsArray, Guid campaignManagerPriorityId, bool isPreparation)
    {
        var managersInCampaign = managerCampaignsArray.Where(x => x.PrioritetId == campaignManagerPriorityId).ToList();
        if (managersInCampaign.Count == 0)
        {
            return false;
        }

        var leadCampaignFilterArray = new Btech.Entities.RightFilterOperand[managersInCampaign.Count];
        for (var i = 0; i < managersInCampaign.Count; i++)
        {
            leadCampaignFilterArray[i] = new Btech.Entities.RightFilterOperand
            {
                ComparisonType = FilterComparisonType.Equal, Value = managersInCampaign[i].CampaignId
            };
        }
        var activitiesLeadInCampaignFilter = new Dictionary<string, object>
        {
            {"BtcResultType", new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
            {"BtcCallResult", new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
            {"LeadCampaignFilterGroup", new Btech.Entities.RightGroupFilterOperand
            {
                LogicalOperation = LogicalOperationStrict.Or,
                Filters = new Dictionary<string, object>
                {
                    {"Lead.BtcLeadCampaign", leadCampaignFilterArray},
                }
            }},
            {"ApplicationOwnerFilterGroup", new Btech.Entities.RightGroupFilterOperand
            {
                LogicalOperation = LogicalOperationStrict.Or,
                Filters = new Dictionary<string, object>
                {
                    {"Owner", new[]{
                        new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""},
                        new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.Equal, Value = _userContactId}}
                    },
                }
            }},
            {"BtcActivityKind", new Guid("d0105919-2301-4838-affa-666b21c69714")},//New
            {"ActivityCategory", new object[] { "e52bd583-7825-e011-8165-00155d043204", "03df85bf-6b19-4dea-8463-d5d49b80bb28" }},//Call1, Call2
            {"Lead.QualifyStatus", new Guid("ceb70b3c-985f-4867-ae7c-88f9dd710688")},
            {"BtcIssuedManager", false}
        };

        var query = new EntitySchemaQuery(_userConnection.EntitySchemaManager, "Activity");
        var columnCount = query.AddColumn(query.CreateAggregationFunction(AggregationTypeStrict.Count, "Id")).Name;
        Btech.Entities.BtcEntityHelper.SetFilters(query, activitiesLeadInCampaignFilter);
        var countEntity = query.GetEntityCollection(_userConnection)[0];
        var count = countEntity?.GetTypedColumnValue<int>(columnCount) ?? 0;

        if (count == 0)
        {
            return false;
        }

        var searchResult = SearchFreeLeadInCampaigns(managersInCampaign);
        if (searchResult.Item1 && !isPreparation)
        {
            UpdateSalesDepartmentSellerCurrentActivity(searchResult.Item2.PrimaryColumnValue);
            SetActivityRightLevel(searchResult.Item2, _userId, _userContactId, true);
            return true;
        }
        if(searchResult.Item1)
        {
            SetOwnerInPreparationActivity(searchResult.Item2, _userId, _userContactId, true);
            return true;
        }
        return false;
    }

    public (bool, Entity) SearchFreeLeadInCampaigns(IEnumerable<ManagerInCampain> campaignsCollection)
    {
        (bool, Entity) result = (false, null);
        var noLimitCampaigns = new List<ManagerInCampain>();

        foreach (var managerCampaign in campaignsCollection)
        {
            var activityLimitCountFilter = new Dictionary<string, object>
            {
                {"Owner", _userContactId},
                {"Lead.BtcLeadCampaign", managerCampaign.CampaignId},
                {"BtcActivityKind", new Guid("d0105919-2301-4838-affa-666b21c69714")},//New
                {"ActivityCategory", new object[] { "e52bd583-7825-e011-8165-00155d043204", "03df85bf-6b19-4dea-8463-d5d49b80bb28" }},//Call1, Call2
                {"BtcIssuedManager", true},
                {"ApplicationStartDateFilterGroup", new Btech.Entities.RightGroupFilterOperand
                    {
                        LogicalOperation = LogicalOperationStrict.And,
                        Filters = new Dictionary<string, object>
                        {
                            {"BtcDateOfIssue", new[]{
                                new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.LessOrEqual,Value = _dateNow},
                                new Btech.Entities.RightFilterOperand {ComparisonType = FilterComparisonType.GreaterOrEqual,Value = DateTime.Today}}
                            }
                        }
                    }
                 }
            };

            var query = new EntitySchemaQuery(_userConnection.EntitySchemaManager, "Activity");
            var columnCount = query.AddColumn(query.CreateAggregationFunction(AggregationTypeStrict.Count, "Id")).Name;
            Btech.Entities.BtcEntityHelper.SetFilters(query, activityLimitCountFilter);
            var countEntity = query.GetEntityCollection(_userConnection)[0];
            var count = countEntity?.GetTypedColumnValue<int>(columnCount) ?? 0;
            if (count >= managerCampaign.LimitInManager)
            {
                continue;
            }

            noLimitCampaigns.Add(managerCampaign);
        }
        if (noLimitCampaigns.Count <= 0)
        {
            return result;
        }

        var leadCampaignFilterArray = new RightFilterOperand[noLimitCampaigns.Count];
        for (var i = 0; i < noLimitCampaigns.Count; i++)
        {
            leadCampaignFilterArray[i] = new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = noLimitCampaigns[i].CampaignId };
        }
        var activitiesLeadInNoLimitCampaignFilter = new Dictionary<string, object>
        {
            { "BtcResultType", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
            { "BtcCallResult", new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""}},
            { "LeadCampaignFilterGroup", new RightGroupFilterOperand
            {
                LogicalOperation = LogicalOperationStrict.Or,
                Filters = new Dictionary<string, object>
                {
                    {"Lead.BtcLeadCampaign", leadCampaignFilterArray},
                }
            }},
            { "ApplicationOwnerFilterGroup", new RightGroupFilterOperand
            {
                LogicalOperation = LogicalOperationStrict.Or,
                Filters = new Dictionary<string, object>
                {
                    {"Owner", new[]{
                        new RightFilterOperand {ComparisonType = FilterComparisonType.IsNull, Value = ""},
                        new RightFilterOperand {ComparisonType = FilterComparisonType.Equal, Value = _userContactId}}
                    }
                }
            }},
            { "BtcActivityKind", new Guid("d0105919-2301-4838-affa-666b21c69714")},//New
            { "ActivityCategory", new object[] { "e52bd583-7825-e011-8165-00155d043204", "03df85bf-6b19-4dea-8463-d5d49b80bb28" }},//Call1, Call2
            { "Lead.QualifyStatus", new Guid("ceb70b3c-985f-4867-ae7c-88f9dd710688")},
            { "BtcIssuedManager", false},
            { "BtcIsArchival", false}
        };
        var columns = new List<string> { "Lead.BtcLeadCampaign", "Lead.BtcActivityPriority", "Lead.LeadType", "Lead.CreatedOn" };
        var createdOnOrderedColumnOperand = new ColumnOperand
        {
            ColumnName = "Lead.BtcActivityPriority",
            OrderDirection = OrderDirection.Descending,
            OrderPosition = 0
        };
        var maxPriorityActivities = BtcEntityHelperBase.GetEntities(
            "Activity",
            activitiesLeadInNoLimitCampaignFilter,
            columns,
            new[] { createdOnOrderedColumnOperand },
            _userConnection,
            false,
            true,
            1);
        if (maxPriorityActivities is null || maxPriorityActivities.Count == 0)
        {
            return result;
        }

        result.Item1 = true;
        result.Item2 = maxPriorityActivities[0];
        return result;
    }

    public void PopupNotification(string textMessage, Guid sysUserId)
    {
        var messageJson = JsonConvert.SerializeObject(new { message = textMessage, userId = sysUserId });
        Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson);
    }

    public void SetOwnerInPreparationActivity(Entity nextActivity, Guid roleManagerId, Guid userContactId, bool needCheckCurrentState = false)
    {
        var nextActivityId = nextActivity.PrimaryColumnValue;

        if (needCheckCurrentState)
        {
            if (BtcExpertusCacheStore.IsActivityInIssuedActivities(nextActivityId))
            {
                PreparationNextActivity();
                return;
            }

            if (BtcExpertusCacheStore.DateDropIssuedActivities < DateTime.Now.AddDays(-1))
            {
                BtcExpertusCacheStore.DropIssuedActivities();
            }
        }
        BtcExpertusCacheStore.AddActivityInIssuedActivities(nextActivityId);

        nextActivity.SetColumnValue("BtcIsPrepared", true);
        nextActivity.SetColumnValue("OwnerId", userContactId);
        nextActivity.Save(false);

        _userConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(
            roleManagerId, EntitySchemaRecordRightOperation.Read, "Activity", nextActivityId);
        _userConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(
            roleManagerId, EntitySchemaRecordRightOperation.Edit, "Activity", nextActivityId);
    }

    public void SetActivityRightLevel(
        Entity nextActivity,
        Guid roleManagerId,
        Guid userContactId,
        bool needCheckCurrentState = false)
    {
        var nextActivityId = nextActivity.PrimaryColumnValue;

        if (needCheckCurrentState)
        {
            if (BtcExpertusCacheStore.IsActivityInIssuedActivities(nextActivityId))
            {
                SearchActivityInCampaign(false);
                return;
            }
            if (BtcExpertusCacheStore.DateDropIssuedActivities < DateTime.Now.AddDays(-1))
            {
                BtcExpertusCacheStore.DropIssuedActivities();
            }
        }
        BtcExpertusCacheStore.AddActivityInIssuedActivities(nextActivityId);

        nextActivity.SetColumnValue("BtcIssuedManager", true);
        nextActivity.SetColumnValue("OwnerId", userContactId);
        nextActivity.SetColumnValue("BtcDateOfIssue", DateTime.Now);
        nextActivity.Save(false);
        var leadEntity = BtcEntityHelperBase.GetEntity("Lead", nextActivity.GetTypedColumnValue<Guid>("LeadId"), _userConnection);
        if (leadEntity != null)
        {
            leadEntity.SetColumnValue("OwnerId", userContactId);
            leadEntity.Save(false);
        }

        _userConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(roleManagerId, "Activity",
            nextActivityId, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Allow);
        _userConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(roleManagerId, "Activity",
            nextActivityId, EntitySchemaRecordRightOperation.Edit, EntitySchemaRecordRightLevel.Allow);

        var userId = _userConnection.CurrentUser.Id;
        var messageJson = JsonConvert.SerializeObject(new { userId });

        Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcMTSFERActivityReload", messageJson);
    }

    private void UpdateSalesDepartmentSellerCurrentActivity(Guid activityId)
    {
        SysSettings.SetValue(_userConnection, "SalesDepartmentSellerCurrentActivity", activityId);
    }
}
