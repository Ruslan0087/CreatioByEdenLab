namespace Terrasoft.Configuration
{

	using Newtonsoft.Json;
	using Newtonsoft.Json.Linq;
	using System;
	using System.Linq;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Drawing;
	using System.Globalization;
	using System.IO;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Process;
	using Terrasoft.Core.Process.Configuration;
	using Btech.Base.Entities;
	using Btech.Base.Log;
    using global::Common.Logging;

    #region Class: BtcManagersInCampania_BtechMTSFEREventsProcess

    public partial class BtcManagersInCampania_BtechMTSFEREventsProcess<TEntity>
	{

		#region Methods: Public
		
		public void PopupNotify(string textMessage)
		{
			var userId = UserConnection.CurrentUser.Id;
			
			var messageJson = JsonConvert.SerializeObject(new {message = textMessage, userId = userId });
			
			Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson); // виводимо текст повідомлення на екран
		}
		
		public virtual void BtcSaving()
		{
			var changedColumnValues = Entity.GetChangedColumnValues();
			if(changedColumnValues.Any(x => x.Name == "Id"))
            {
            	return;
            }
            if(changedColumnValues.Any(x => x.Name == "BtcPrioritetInManagerId" || x.Name == "BtcLimitInManager" || x.Name == "BtcBtcMcferCampaignId" || x.Name == "BtcManagerInCampaniaId"))
            {
            	BtcExpertusCacheStore.DropManagerInActiveCampain();
            }
		}
		
		public virtual void BtcInserting()
		{
			Guid managerInCampaniaId = Entity.GetTypedColumnValue<Guid>("BtcManagerInCampaniaId");
			Guid mcferCampaignId = Entity.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId");
			var managerInCampaniaEntities = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
				new Dictionary<string, object>
				{
					{"BtcBtcMcferCampaign", mcferCampaignId},
					{"BtcManagerInCampania", managerInCampaniaId}
				}, UserConnection);
			if(managerInCampaniaEntities != null && managerInCampaniaEntities.Count() > 0)
			{
				string erroeMessage = "Неможливо додати запис. Обраний запис вже додано.";
				PopupNotify(erroeMessage);
				throw new Exception(erroeMessage);
			}
		}
		
		public virtual void BtcManagersInCampaniaInserted()
		{
			BtcExpertusCacheStore.DropManagerInActiveCampain();
			Guid managerContactId = Entity.GetTypedColumnValue<Guid>("BtcManagerInCampaniaId");
			Guid campainId = Entity.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId");
			Entity campainEntity = BtcEntityHelperBase.GetEntity("BtcMcferCampaign", campainId, UserConnection);
			//BtcLogHelperBase.AddRecordLog("BtcManagersInCampaniaInserted", $"managerContactId ={managerContactId}, campainId = {campainId}", UserConnection);
			if(managerContactId == default || campainId == default || campainEntity == null)
			{
				return;
			}
			
			EntityCollection prescriptInCampainEntities = BtcEntityHelperBase.GetEntities("BtcPrescriptInCampania",
				new Dictionary<string, object>
				{
					{"BtcBtcMcferCampaign", campainId}
				}, UserConnection);
			//BtcLogHelperBase.AddRecordLog("BtcManagersInCampaniaInserted", $"prescriptInCampainEntities.Count ={prescriptInCampainEntities.Count}", UserConnection);
			if(prescriptInCampainEntities == null || prescriptInCampainEntities.Count == 0)
			{
				return;
			}
			
			List<Guid> prescriptIds = new List<Guid>();
			
			foreach(var prescript in prescriptInCampainEntities)
			{
				Guid priscrId = prescript.GetTypedColumnValue<Guid>("BtcPrescriptId");
				if(priscrId != default)
				prescriptIds.Add(priscrId);
			}
			
			Entity managerUserEntity = BtcEntityHelperBase.GetEntity("SysAdminUnit",
				new Dictionary<string, object>
				{
					{"Contact", managerContactId}
				}, new List<string> {}, UserConnection);
			
			if(managerUserEntity != null && prescriptIds != null && prescriptIds.Count > 0 && campainEntity.GetTypedColumnValue<Guid>("BtcCampaniaStageId") == new Guid("27f566b7-f79e-43dc-81c1-b790985ad5cb"))
			{
				//BtcLogHelperBase.AddRecordLog("BtcManagersInCampaniaInserted", $"managerUserEntity ={managerUserEntity.GetTypedColumnValue<string>("Name")}", UserConnection);
				List<Entity> lots = GetLots(prescriptIds);
				//BtcLogHelperBase.AddRecordLog("BtcManagersInCampaniaInserted", $"prescriptIds.Count ={prescriptIds.Count}", UserConnection);
				//BtcLogHelperBase.AddRecordLog("BtcManagersInCampaniaInserted", $"lots.Count ={lots.Count}", UserConnection);
				if(lots.Count > 0)
				{
					SetLotRightLevel(managerUserEntity.PrimaryColumnValue, lots);
				}
			}
		}
		
		public virtual void BtcManagersInCampaniaDeleted()
		{
			Guid managerContactId = Entity.GetTypedColumnValue<Guid>("BtcManagerInCampaniaId");
			Guid campainId = Entity.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId");
			LogManager.GetLogger("BtcManagersInCampania").Info($"BtcManagersInCampaniaDeleted managerContactId = {managerContactId}, campainId = {campainId}");
			if(managerContactId == default || campainId == default)
			{
				return;
			}
			
			EntityCollection prescriptInCampainEntities = BtcEntityHelperBase.GetEntities("BtcPrescriptInCampania",
				new Dictionary<string, object>
				{
					{"BtcBtcMcferCampaign", campainId}
				}, UserConnection);
			
			LogManager.GetLogger("BtcManagersInCampania").Info($"prescriptInCampainEntities.Count ={prescriptInCampainEntities.Count}");
			
			if(prescriptInCampainEntities == null || prescriptInCampainEntities.Count == 0)
			{
				return;
			}
			
			Entity managerUserEntity = BtcEntityHelperBase.GetEntity("SysAdminUnit",
				new Dictionary<string, object>
				{
					{"Contact", managerContactId}
				}, new List<string> {}, UserConnection);
			if(managerUserEntity == null) return;
			var isUserInRole = Btech.Base.Entities.BtcEntityHelperBase.GetEntities("SysUserInRole",
            	new Dictionary<string, object>
            	{
            	    { "SysUser", managerUserEntity.PrimaryColumnValue},
            	    { "SysRole", new Guid("63a3b41f-ff47-4404-8e43-981e381019f5")}
            	}, UserConnection);
			LogManager.GetLogger("BtcManagersInCampania").Info($"isUserInRole.Count() ={isUserInRole.Count()}");
			if(isUserInRole.Count() == 0)
			{
				return;
			}
			
			List<Guid> prescriptIds = new List<Guid>();
			
			foreach(var prescript in prescriptInCampainEntities)
			{
				Guid priscrId = prescript.GetTypedColumnValue<Guid>("BtcPrescriptId");
				if(priscrId != default)
				{
					EntityCollection activeCampainWithPrescript = BtcEntityHelperBase.GetEntities("BtcPrescriptInCampania",
						new Dictionary<string, object>
						{
							{"BtcBtcMcferCampaign", new RightFilterOperand{ ComparisonType = FilterComparisonType.NotEqual, Value = campainId} },
							{"BtcBtcMcferCampaign.BtcCampaniaStage", new Guid("27f566b7-f79e-43dc-81c1-b790985ad5cb")},
							{"[BtcManagersInCampania:BtcBtcMcferCampaign:BtcBtcMcferCampaign].BtcManagerInCampania", managerContactId},
							{"BtcPrescript", priscrId}
						}, UserConnection);
					if(activeCampainWithPrescript.Count() == 0) prescriptIds.Add(priscrId);
				}
			}
			LogManager.GetLogger("BtcManagersInCampania").Info($"prescriptIds.Count ={prescriptIds.Count}");
			if(prescriptIds != null && prescriptIds.Count > 0)
			{
				List<Entity> lots = GetLots(prescriptIds);
				if(lots.Count > 0)
				{
					DeleteRight(managerUserEntity.PrimaryColumnValue, lots);
				}
			}
		}
		
		public List<Entity> GetLots(List<Guid> prescriptIds)
        {
            RightFilterOperand[] prescriptIdsFilter = new RightFilterOperand[prescriptIds.Count()];
            for (int i = 0; i < prescriptIdsFilter.Length; i++)
            {
                prescriptIdsFilter[i] = new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = prescriptIds[i] };
            }

            var lotEntities = BtcEntityHelperBase.GetEntities("BtcLot",
                new Dictionary<string, object>
                {
                    {"BtcLotNakazFilterGroup", new RightGroupFilterOperand() {
                        LogicalOperation = LogicalOperationStrict.Or,
                        Filters = new Dictionary<string, object>
                        {
                            {"BtcLotNakaz", prescriptIdsFilter},
                        }
                    }},
                    {"BtcLotTerm1", new RightFilterOperand{ ComparisonType = FilterComparisonType.LessOrEqual, Value = DateTime.Now} },
                    {"BtcLotTerm2", new RightFilterOperand{ ComparisonType = FilterComparisonType.Greater, Value = DateTime.Now} },
                }, new List<string> { }, UserConnection).ToList();
            return lotEntities;
        }
		
		public void SetLotRightLevel(Guid managerUserId, List<Entity> lots)
		{
			foreach(var lot in lots)
			{
				try
				{
					
					UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(managerUserId, "BtcLot",
						lot.PrimaryColumnValue, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Allow);
					
				}
				catch (Exception ex)
				{
                    LogManager.GetLogger("Error").Error(ex.Message, ex);
				}
			}
		}
		
		public void DeleteRight(Guid managerUserId, List<Entity> lots)
		{
			foreach(var lot in lots)
			{
				try
				{
					
					UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(managerUserId, "BtcLot",
						lot.PrimaryColumnValue, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Deny);
				}
				catch (Exception ex)
				{
                    LogManager.GetLogger("Error").Error(ex.Message, ex);
				}
			}
		}
		#endregion

	}

	#endregion

}

