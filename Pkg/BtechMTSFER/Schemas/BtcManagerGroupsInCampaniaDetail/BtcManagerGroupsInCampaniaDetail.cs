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

	#region Class: BtcManagerGroupsInCampaniaDetail_BtechMTSFEREventsProcess

	public partial class BtcManagerGroupsInCampaniaDetail_BtechMTSFEREventsProcess<TEntity>
	{

		#region Methods: Public
		
		public void PopupNotify(string textMessage)
		{
			var userId = UserConnection.CurrentUser.Id;
			
			var messageJson = JsonConvert.SerializeObject(new {message = textMessage, userId = userId });
			
			Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson); // виводимо текст повідомлення на екран
		}
		
		public virtual void BtcInserting()
		{
			Guid managerGroupId = Entity.GetTypedColumnValue<Guid>("BtcManagerGroupId");
			Guid mcferCampaignId = Entity.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId");
			var managerGroupEntities = BtcEntityHelperBase.GetEntities("BtcManagerGroupsInCampaniaDetail",
				new Dictionary<string, object>
				{
					{"BtcBtcMcferCampaign", mcferCampaignId},
					{"BtcManagerGroup", managerGroupId}
				}, UserConnection);
			if(managerGroupEntities != null && managerGroupEntities.Count() > 0)
			{
				string erroeMessage = "Неможливо додати запис. Обраний запис вже додано.";
				PopupNotify(erroeMessage);
				throw new Exception("Неможливо додати запис. Обраний запис вже додано.");
			}
		}
		
		public virtual void BtcInserted()
		{
			Guid managerGroupId = Entity.GetTypedColumnValue<Guid>("BtcManagerGroupId");
			Guid campaniaId = Entity.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId");
			if(managerGroupId == Guid.Empty || campaniaId == Guid.Empty) return;
			
			var managersInGroup = BtcEntityHelperBase.GetEntities("Contact",
				new Dictionary<string, object>
				{
					{"BtcContactUsersGroup3", managerGroupId},
					{"Type", new Guid("60733efc-f36b-1410-a883-16d83cab0980")}//Співробітник
				}, UserConnection);
			foreach(Entity manager in managersInGroup)
			{
				Entity managerInCampania = BtcEntityHelperBase.GetEntity("BtcManagersInCampania",
					new Dictionary<string, object>
					{
						{"BtcBtcMcferCampaign", campaniaId},
						{"BtcManagerInCampania", manager.PrimaryColumnValue}
					}, UserConnection);
				if(managerInCampania == null) 
				{
					var campaniaEntity = BtcEntityHelperBase.GetEntity("BtcMcferCampaign", campaniaId, UserConnection);
					Entity newManagerInCampania = BtcEntityHelperBase.CreateEntity("BtcManagersInCampania", UserConnection);
					newManagerInCampania.SetColumnValue("BtcBtcMcferCampaignId", campaniaId);
					newManagerInCampania.SetColumnValue("BtcManagerInCampaniaId", manager.PrimaryColumnValue);
					if(campaniaEntity != null)
					{
						newManagerInCampania.SetColumnValue("BtcPrioritetInManagerId", campaniaEntity.GetTypedColumnValue<Guid>("BtcPriorityId"));
						newManagerInCampania.SetColumnValue("BtcLimitInManager", campaniaEntity.GetTypedColumnValue<int>("BtcCampaniaDayLimit"));
					}
					newManagerInCampania.Save(false);
				}
			}
		}
		
		public virtual void BtcDeleting()
		{
			Guid managerGroupId = Entity.GetTypedColumnValue<Guid>("BtcManagerGroupId");
			Guid campaniaId = Entity.GetTypedColumnValue<Guid>("BtcBtcMcferCampaignId");
			if(managerGroupId == Guid.Empty || campaniaId == Guid.Empty) return;
			
			var managersInCampania = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
				new Dictionary<string, object>
				{
					{"BtcBtcMcferCampaign", campaniaId},
					{"BtcManagerInCampania.BtcContactUsersGroup3", managerGroupId}
				}, UserConnection);
			if(managersInCampania.Count > 0) 
			{
				for (int i = managersInCampania.Count-1; i >= 0; i--)
            	{
            		managersInCampania[i].Delete();
            	}
			}
		}
		#endregion

	}

	#endregion

}

