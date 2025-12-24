using Btech.Base.Entities;
using System;
using System.Collections.Generic;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.DB;

public static class BtcExpertusCacheStore
{
    private static List<ManagerInCampain> _managerInActiveCampainCollection;
    private static DateTime _dateDropManagerInActiveCampain = DateTime.Now;

    private static Dictionary<Guid, int> _productsPriorityValues = new Dictionary<Guid, int>();
    private static DateTime _dateDropProductsPriorityValues = DateTime.Now;

    private static HashSet<Guid> _issuedActivities = new HashSet<Guid>();
    private static DateTime _dateDropIssuedActivities = DateTime.Now;

    public static DateTime DateDropIssuedActivities { get => _dateDropIssuedActivities; }

    public static bool IsActivityInIssuedActivities(Guid activityId)
    {
        lock (_issuedActivities)
        {
            var check = _issuedActivities.Contains(activityId);
            if (!check)
            {
                _issuedActivities.Add(activityId);
            }
            return check;
        }
    }

    public static void AddActivityInIssuedActivities(Guid activityId)
    {
        lock (_issuedActivities)
        {
            _issuedActivities.Add(activityId);
        }
    }

    public static void DropIssuedActivities()
    {
        _dateDropIssuedActivities = DateTime.Now;
        lock (_issuedActivities)
        {
            _issuedActivities.Clear();
        }
    }

    public static void DropManagerInActiveCampain()
    {
        if (_managerInActiveCampainCollection != null)
        {
            lock (_managerInActiveCampainCollection)
            {
                _managerInActiveCampainCollection = null;
                _dateDropManagerInActiveCampain = DateTime.Now;
            }
        }
    }

    public static void DropProductsPriorityValues()
    {
        if (_productsPriorityValues != null)
        {
            lock (_productsPriorityValues)
            {
                _productsPriorityValues.Clear();
                _dateDropProductsPriorityValues = DateTime.Now;
            }
        }
    }

    public static Dictionary<Guid, int> GetProductsPriorityValues(UserConnection userConnection)
    {
        if (DateTime.Now.AddHours(-24) > _dateDropProductsPriorityValues)
        {
            DropProductsPriorityValues();
        }
        if (_productsPriorityValues == null || _productsPriorityValues.Count == 0)
        {
            FillProductsPriorityValues(userConnection);
        }
        return _productsPriorityValues;
    }
    
    private static void FillProductsPriorityValues(UserConnection userConnection)
    {
        _productsPriorityValues = new Dictionary<Guid, int>();
        lock (_productsPriorityValues)
        {
            var select = new Select(userConnection)
                .Column("BtcProductPriorityPP", "BtcPriority")
                .Column("BtcProductPriorityPP", "BtcProductId")
                .From("BtcProductPriorityPP");
            using (var dbExecutor = userConnection.EnsureDBConnection())
            {
                using (var reader = select.ExecuteReader(dbExecutor))
                {
                    while (reader.Read())
                    {
                        var priority = reader.GetColumnValue<int>("BtcPriority");
                        var productId = reader.GetColumnValue<Guid>("BtcProductId");
                        if (productId != null)
                        {
                            _productsPriorityValues[productId] = priority;
                        }
                    }
                }
            }
        }
    }

    public static List<ManagerInCampain> GetManagerInActiveCampain(UserConnection userConnection)
    {
        if (DateTime.Now.AddHours(-8) > _dateDropManagerInActiveCampain)
        {
            DropManagerInActiveCampain();
        }
        if (_managerInActiveCampainCollection == null || _managerInActiveCampainCollection.Count == 0)
        {
            FillManagerInCampainCollection(userConnection);
        }
        return _managerInActiveCampainCollection;
    }

    private static void FillManagerInCampainCollection(UserConnection userConnection)
    {
        _managerInActiveCampainCollection = new List<ManagerInCampain>();
        lock (_managerInActiveCampainCollection)
        {
            var newManagerInCampain = new List<ManagerInCampain>();
            var managerInCampainEntities = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                new Dictionary<string, object>
                {
                    {"BtcBtcMcferCampaign.BtcCampaniaStage", new Guid("27f566b7-f79e-43dc-81c1-b790985ad5cb")}//Active
                },
                new List<string>
                {
                    "BtcBtcMcferCampaign.BtcCampaniaStage",
                    "BtcBtcMcferCampaign.BtcStartHour",
                    "BtcBtcMcferCampaign.BtcStartMinutes",
                    "BtcBtcMcferCampaign.BtcFinishHour",
                    "BtcBtcMcferCampaign.BtcFinishMinutes",
                    "BtcBtcMcferCampaign.BtcName",
                    "BtcManagerInCampania",
                    "BtcBtcMcferCampaign",
                    "BtcPrioritetInManager",
                    "BtcChimeCallPerDay",
                    "BtcFactPutIntoWork",
                    "BtcLimitInManager",
                    "Id"
                }, userConnection, false, false);

            if (managerInCampainEntities != null && managerInCampainEntities.Count > 0)
            {
                foreach (var manager in managerInCampainEntities)
                {
                    var managerForFill = new ManagerInCampain
                    {
                        ManagerId = manager.GetTypedColumnValue<Guid>("BtcManagerInCampaniaId"),
                        CampaignId = manager.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId"),
                        PrioritetId = manager.GetTypedColumnValue<Guid>("BtcPrioritetInManagerId"),
                        CampaniaStageId = manager.GetTypedColumnValue<Guid>("BtcBtcMcferCampaign_BtcCampaniaStageId"),
                        ChimeCallPerDay = manager.GetTypedColumnValue<int>("BtcChimeCallPerDay"),
                        FactPutIntoWork = manager.GetTypedColumnValue<int>("BtcFactPutIntoWork"),
                        LimitInManager = manager.GetTypedColumnValue<int>("BtcLimitInManager"),
                        CampaignStartHour = manager.GetTypedColumnValue<int>("BtcBtcMcferCampaign_BtcStartHour"),
                        CampaignFinishHour = manager.GetTypedColumnValue<int>("BtcBtcMcferCampaign_BtcFinishHour"),
                        CampaignStartMinutes = manager.GetTypedColumnValue<int>("BtcBtcMcferCampaign_BtcStartMinutes"),
                        CampaignFinishMinutes = manager.GetTypedColumnValue<int>("BtcBtcMcferCampaign_BtcFinishMinutes"),
                        CampaignName = manager.GetTypedColumnValue<string>("BtcBtcMcferCampaign_BtcName")
                    };

                    newManagerInCampain.Add(managerForFill);
                }

                _managerInActiveCampainCollection = newManagerInCampain;
            }
        }
    }
}

public class ManagerInCampain
{
    public Guid ManagerId { get; set; }
    public Guid CampaignId { get; set; }
    public Guid PrioritetId { get; set; }
    public Guid CampaniaStageId { get; set; }
    public int ChimeCallPerDay { get; set; }
    public int FactPutIntoWork { get; set; }
    public int LimitInManager { get; set; }
    public int CampaignStartHour { get; set; }
    public int CampaignFinishHour { get; set; }
    public int CampaignStartMinutes { get; set; }
    public int CampaignFinishMinutes { get; set; }
    public string CampaignName { get; set; }
}
