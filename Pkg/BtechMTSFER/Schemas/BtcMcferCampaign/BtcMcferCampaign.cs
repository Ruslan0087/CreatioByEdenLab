namespace Terrasoft.Configuration
{

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using Terrasoft.Common;
    using Terrasoft.Core;
    using Terrasoft.Core.Configuration;
    using Terrasoft.Core.Entities;
    using Terrasoft.Core.Process;
    using Terrasoft.Core.Process.Configuration;
    using Btech.Base.Entities;
    using Btech.Base.Log;
    using global::Common.Logging;

    #region Class: BtcMcferCampaign_BtechMTSFEREventsProcess

    public partial class BtcMcferCampaign_BtechMTSFEREventsProcess<TEntity>
    {
        #region Methods: Public

        public virtual void BtcSaving()
        {
            var changedColumnValues = Entity.GetChangedColumnValues();
            BtcExpertusCacheStore.DropManagerInActiveCampain();
            if (changedColumnValues.Any(x => x.Name == "Id"))
            {
                return;
            }
            if (changedColumnValues.Any(x => x.Name == "BtcPriorityId"))
            {
                Guid priorityId = Entity.GetTypedColumnValue<Guid>("BtcPriorityId");
                if (priorityId != default(Guid))
                {
                    var managerInCampania = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                        new Dictionary<string, object>
                        {
                            {"BtcBtcMcferCampaign", Entity.PrimaryColumnValue}
                        }, UserConnection);

                    foreach (Entity manager in managerInCampania)
                    {
                        manager.SetColumnValue("BtcPrioritetInManagerId", priorityId);
                        manager.Save(false);
                    }
                }
            }
            if (changedColumnValues.Any(x => x.Name == "BtcCampaniaDayLimit"))
            {
                int limit = Entity.GetTypedColumnValue<int>("BtcCampaniaDayLimit");
                var managerInCampania = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                    new Dictionary<string, object>
                    {
                        {"BtcBtcMcferCampaign", Entity.PrimaryColumnValue}
                    }, UserConnection);

                foreach (Entity manager in managerInCampania)
                {
                    manager.SetColumnValue("BtcLimitInManager", limit);
                    manager.Save(false);
                }
            }
            if (changedColumnValues.Any(x => x.Name == "BtcCampaniaStageId") && Entity.GetTypedColumnValue<Guid>("BtcCampaniaStageId") == new Guid("9149d397-378c-48f7-910f-1f7f4dc8dc7e"))//Неактивна
            {
                DeleteOrdSetLotRight(Entity.PrimaryColumnValue, false);
            }
            if (changedColumnValues.Any(x => x.Name == "BtcCampaniaStageId") && Entity.GetTypedColumnValue<Guid>("BtcCampaniaStageId") == new Guid("27f566b7-f79e-43dc-81c1-b790985ad5cb"))//Активна
            {
                DeleteOrdSetLotRight(Entity.PrimaryColumnValue, true);
            }
        }

        public void DeleteOrdSetLotRight(Guid campainId, bool setRight)
        {
            EntityCollection managerEntities = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                new Dictionary<string, object>
                {
                    {"BtcBtcMcferCampaign", campainId},
                    {"[SysAdminUnit:Contact:BtcManagerInCampania].[SysUserInRole:SysUser].SysRole", new Guid("63a3b41f-ff47-4404-8e43-981e381019f5")}
                }, UserConnection);

            EntityCollection prescriptInCampainEntities = BtcEntityHelperBase.GetEntities("BtcPrescriptInCampania",
                new Dictionary<string, object>
                {
                    {"BtcBtcMcferCampaign", campainId},
                    {"BtcPrescript.BtcLotValidityDate", new RightFilterOperand{ ComparisonType = FilterComparisonType.Greater, Value = DateTime.Today}}
                }, UserConnection);
            if (prescriptInCampainEntities == null || prescriptInCampainEntities.Count == 0 || managerEntities == null || managerEntities.Count == 0)
            {
                return;
            }

            List<Guid> prescriptIds = new List<Guid>();

            foreach (var prescript in prescriptInCampainEntities)
            {
                Guid priscrId = prescript.GetTypedColumnValue<Guid>("BtcPrescriptId");
                if (priscrId != default)
                {
                    prescriptIds.Add(priscrId);
                }
            }

            Dictionary<Entity, List<Entity>> usersAndLots = GetUsersLotMapping(prescriptIds, managerEntities, campainId, setRight);
            if (usersAndLots.Count != 0)
            {
                if (!setRight)
                {
                    DeleteRight(usersAndLots);
                }
                else
                {
                    SetRight(usersAndLots);
                }
            }
        }

        private Dictionary<Entity, List<Entity>> GetUsersLotMapping(List<Guid> prescriptIds, EntityCollection managerEntities, Guid campainId, bool setRight)
        {
            Dictionary<Entity, List<Entity>> usersAndLots = new Dictionary<Entity, List<Entity>>();
            List<Entity> lots = new List<Entity>();
            if (!setRight)
            {
                foreach (var manager in managerEntities)
                {
                    Guid managerContactId = manager.GetTypedColumnValue<Guid>("BtcManagerInCampaniaId");
                    if (managerContactId == default)
                    {
                        continue;
                    }
                    var userEntity = BtcEntityHelperBase.GetEntity("SysAdminUnit",
                        new Dictionary<string, object>
                        {
                            {"Contact", managerContactId}
                        }, new List<string> { }, UserConnection);
                    if (userEntity != null)
                    {
                        foreach (var prescriptId in prescriptIds)
                        {
                            EntityCollection activeCampainWithPrescript = BtcEntityHelperBase.GetEntities("BtcPrescriptInCampania",
                                new Dictionary<string, object>
                                {
                                    {"BtcBtcMcferCampaign", new RightFilterOperand{ ComparisonType = FilterComparisonType.NotEqual, Value = campainId} },
                                    {"BtcBtcMcferCampaign.BtcCampaniaStage", new Guid("27f566b7-f79e-43dc-81c1-b790985ad5cb")},
                                    {"BtcPrescript", prescriptId},
                                    {"BtcBtcMcferCampaign.[BtcManagersInCampania:BtcBtcMcferCampaign].BtcManagerInCampania", managerContactId}
                                }, UserConnection);
                            if (!activeCampainWithPrescript.Any())
                            {
                                var lotEntities = BtcEntityHelperBase.GetEntities("BtcLot",
                                    new Dictionary<string, object>
                                    {
                                        {"BtcLotNakaz", prescriptId}
                                    }, new List<string> { }, UserConnection).ToList();
                                lots.AddRange(lotEntities);
                            }
                            else
                            {
                                foreach (var activeCampain in activeCampainWithPrescript)
                                {
                                    EntityCollection managerInActiveCampainEntities = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                                        new Dictionary<string, object>
                                        {
                                            {"BtcBtcMcferCampaign", activeCampain.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId")},
                                            {"BtcManagerInCampania", managerContactId}
                                        }, UserConnection);
                                    if (!managerInActiveCampainEntities.Any())
                                    {
                                        var lotEntities = BtcEntityHelperBase.GetEntities("BtcLot",
                                            new Dictionary<string, object>
                                            {
                                                {"BtcLotNakaz", prescriptId}
                                            }, new List<string> { }, UserConnection).ToList();
                                        lots.AddRange(lotEntities);
                                    }
                                }
                            }

                        }
                        List<Entity> listLot = new List<Entity>();
                        listLot.AddRange(lots);
                        usersAndLots.Add(userEntity, listLot);
                    }
                    lots.Clear();
                }
            }
            else
            {
                foreach (var manager in managerEntities)
                {
                    Guid managerContactId = manager.GetTypedColumnValue<Guid>("BtcManagerInCampaniaId");
                    if (managerContactId == default)
                    {
                        continue;
                    }
                    var userEntity = BtcEntityHelperBase.GetEntity("SysAdminUnit",
                        new Dictionary<string, object>
                        {
                            {"Contact", managerContactId}
                        }, new List<string> { }, UserConnection);
                    if (userEntity != null)
                    {
                    	foreach (var prescriptId in prescriptIds)
                    	{
                        	var lotEntities = BtcEntityHelperBase.GetEntities("BtcLot",
                        	    new Dictionary<string, object>
                        	    {
                        	        {"BtcLotNakaz", prescriptId}
                        	    }, new List<string> { }, UserConnection).ToList();
                        	lots.AddRange(lotEntities);
                    	}
                    }
                    List<Entity> listLot = new List<Entity>();
                    listLot.AddRange(lots);
                    usersAndLots.Add(userEntity, listLot);
                    lots.Clear();
                }
            }
            return usersAndLots;
        }

        public void SetRight(Dictionary<Entity, List<Entity>> usersAndLots)
        {
            try
            {
                foreach (var usersLots in usersAndLots)
                {
                    foreach (var lot in usersLots.Value)
                    {
                        UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(usersLots.Key.PrimaryColumnValue, "BtcLot",
                        lot.PrimaryColumnValue, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Allow);
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error(ex.Message, ex);
            }
        }

        public void DeleteRight(Dictionary<Entity, List<Entity>> usersAndLots)
        {
            try
            {
                foreach (var usersLots in usersAndLots)
                {
                    foreach (var lot in usersLots.Value)
                    {
                        UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(usersLots.Key.PrimaryColumnValue, "BtcLot",
                        lot.PrimaryColumnValue, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Deny);
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error(ex.Message, ex);
            }
        }
        #endregion

    }

    #endregion

}
