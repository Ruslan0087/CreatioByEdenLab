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
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Process;
	using Terrasoft.Core.Process.Configuration;
	using Btech.Base.Entities;
	using Btech.Base.Log;
    using global::Common.Logging;

    #region Class: BtcPrescriptInCampania_BtechMTSFEREventsProcess

    public partial class BtcPrescriptInCampania_BtechMTSFEREventsProcess<TEntity>
	{

		#region Methods: Public
		
		public virtual void BtcPrescriptInCampaniaInserted()
		{
			try
			{
				Guid prescriptId = Entity.GetTypedColumnValue<Guid>("BtcPrescriptId");
				Guid campainId = Entity.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId");
				Entity campainEntity = BtcEntityHelperBase.GetEntity("BtcMcferCampaign", campainId, UserConnection);
				if(prescriptId == default || campainId == default || campainEntity == null)
				{
					return;
				}
				
				EntityCollection lotEntities = BtcEntityHelperBase.GetEntities("BtcLot",
					new Dictionary<string, object>
					{
						{"BtcLotNakaz", prescriptId},
						{"BtcLotTerm1", new RightFilterOperand{ ComparisonType = FilterComparisonType.LessOrEqual, Value = DateTime.Now} },
                    	{"BtcLotTerm2", new RightFilterOperand{ ComparisonType = FilterComparisonType.Greater, Value = DateTime.Now} }
					}, UserConnection);
				
				EntityCollection managerEntities = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
					new Dictionary<string, object>
					{
						{"BtcBtcMcferCampaign", campainId}
					}, UserConnection);
				
				if(lotEntities != null && lotEntities.Count > 0 && managerEntities != null && managerEntities.Count > 0 && campainEntity.GetTypedColumnValue<Guid>("BtcCampaniaStageId") == new Guid("27f566b7-f79e-43dc-81c1-b790985ad5cb"))//Активна
				{
					List<Entity> managersUsers = GetManagerUsers(managerEntities);
					if(managersUsers.Count > 0)
					{
						SetLotRightLevel(managersUsers, lotEntities);
					}
				}
			}
			catch (Exception ex)
			{
                LogManager.GetLogger("Error").Error(ex.Message, ex);
			}
		}
		
		public virtual void BtcPrescriptInCampaniaDeleted()
		{
			Guid prescriptId = Entity.GetTypedColumnValue<Guid>("BtcPrescriptId");
			Guid campainId = Entity.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId");
			
			EntityCollection lotEntities = BtcEntityHelperBase.GetEntities("BtcLot",
				new Dictionary<string, object>
				{
					{"BtcLotNakaz", prescriptId}
				}, UserConnection);
			
			EntityCollection managerEntities = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
				new Dictionary<string, object>
				{
					{"BtcBtcMcferCampaign", campainId}
				}, UserConnection);
			
			if(lotEntities != null && lotEntities.Count > 0 && managerEntities != null && managerEntities.Count > 0)
			{
				List<Entity> managersUsers = GetManagerUsers(managerEntities);
				if(managersUsers.Count > 0)
				{
					DeleteRight(managersUsers, lotEntities);
				}
			}
		}
		
		public List<Entity> GetManagerUsers(EntityCollection managerEntities)
		{
			List<Entity> managersUsers = new List<Entity>();
			foreach(var manager in managerEntities)
			{
				Guid managerContactId = manager.GetTypedColumnValue<Guid>("BtcManagerInCampaniaId");
				if(managerContactId == default)
				{
					continue;
				}
				var userEntity = BtcEntityHelperBase.GetEntity("SysAdminUnit",
					new Dictionary<string, object>
					{
						{"Contact", managerContactId}
					}, new List<string> {}, UserConnection);
				if(userEntity != null)
				{
					//BtcLogHelperBase.AddRecordLog("BtcPrescriptInCampaniaInserted", $"userEntity.Name ={userEntity.GetTypedColumnValue<string>("Name")}", UserConnection);
					managersUsers.Add(userEntity);
				}
			}
			return managersUsers;
		}
		
		public void SetLotRightLevel(List<Entity> managersUsers, EntityCollection lots)
		{
			try
			{
				foreach(var lot in lots)
				{
					foreach(var manager in managersUsers)
					{
						UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(manager.PrimaryColumnValue, "BtcLot",
							lot.PrimaryColumnValue, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Allow);
					}
				}
			}
			catch (Exception ex)
			{
                LogManager.GetLogger("Error").Error(ex.Message, ex);
			}
		}
		
		public void DeleteRight(List<Entity> managersUsers, EntityCollection lots)
		{
			try
			{
				foreach(var lot in lots)
				{
					foreach(var manager in managersUsers)
					{
						UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(manager.PrimaryColumnValue, "BtcLot",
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

