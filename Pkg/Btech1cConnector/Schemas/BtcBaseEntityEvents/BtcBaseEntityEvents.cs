using Btech;
using Btech.Base.Entities;
using Btech.Base.Log;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Common;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;

[EntityEventListener(SchemaName = "BaseEntity")]
public class BtcBaseEntityEvents : BaseEntityEventListener
{
	public override void OnDeleted(object sender, EntityAfterEventArgs e)
	{
		base.OnDeleted(sender, e);
		Entity entity = (Entity)sender;
		var UserConnection = entity.UserConnection;
		
		if (!Terrasoft.Core.Configuration.SysSettings.TryGetValue(UserConnection, "BtcDeleteIn1C", out object deleteIn1C) || deleteIn1C == null || !(bool)deleteIn1C)
		{
			return;
		}
		
		string res = "OK";
		string jsonBPM = "";
		try
		{
			if ((bool)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcStopSending"))
			{
				return;
			}
			var mappingId = BtcIntegrationHelper.GetMappingIdsForSendingForDeletion(entity.SchemaName, new Dictionary<string, Entity> { { entity.PrimaryColumnValue.ToString(), entity } }, UserConnection)?.FirstOrDefault().Key ?? Guid.Empty;
			BtcLogHelperBase.AddRecordLog("BtcBaseEntityEvents_MarkDeleted1C  ", "mappingId", mappingId, UserConnection);
			if (mappingId == Guid.Empty) return;
			var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(mappingId, UserConnection);
			var searchField = newConfig.SearchField;
			if (string.IsNullOrWhiteSpace(searchField))
			{
				var messageJson = JsonConvert.SerializeObject(new { message = "Некоректный мапинг для удаления", userId = UserConnection.CurrentUser.Id });
				BtcLogHelperBase.AddRecordLog("BtcOrderHelper_MarkDeleted1C  ", "Некоректный мапинг для удаления", messageJson, UserConnection);
				Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson); // виводимо текст повідомлення на екран
			}
			var id1C = entity.GetTypedColumnValue<string>(newConfig.SearchField);
			BtcLogHelperBase.AddRecordLog("BtcBaseEntityEvents_MarkDeleted1C  ", "id1C", id1C, UserConnection);
			if (string.IsNullOrWhiteSpace(id1C)) return;

			var sendingConfig = new { RecordId = id1C, Source = newConfig.TableExternal.Split(new String[] { "." }, StringSplitOptions.None).FirstOrDefault(), Type = newConfig.DocumentType1C["SetDataCode"] };
			using (Btech.WebReference_Main1C.WebServiceForBPM service = new Btech.WebReference_Main1C.WebServiceForBPM(UserConnection))
			{
				string BtcMain1CLogin = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMain1CLogin");
				string BtcMain1CPass = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMain1CPass");

				service.SoapVersion = System.Web.Services.Protocols.SoapProtocolVersion.Soap12;
				service.Credentials = new System.Net.NetworkCredential(BtcMain1CLogin, BtcMain1CPass);
				jsonBPM = JsonConvert.SerializeObject(sendingConfig, Formatting.Indented);
				res = service.CallOperation("MarkDeleted", jsonBPM);
				BtcLogHelperBase.AddRecordLog("BtcBaseEntityEvents_MarkDeleted1C  ", "res",res, UserConnection);
				if (res == "Не указана запись" || res == "Не указан тип" || res == "Не указан источник" || res == "Некорректный параметр")
				{
					var messageJson = JsonConvert.SerializeObject(new { message = res, userId = UserConnection.CurrentUser.Id });
					BtcLogHelperBase.AddRecordLog("BtcBaseEntityEvents_MarkDeleted1C  ", res, messageJson, UserConnection);
					Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson); // виводимо текст повідомлення на екран
				}
				string[] Value = res.Split(new char[] { '|' });
				if (!((Value.Length == 3) && Value[2] == "Успешно"))
				{
					var messageJson = JsonConvert.SerializeObject(new { message = "Ошибка удаления", userId = UserConnection.CurrentUser.Id });
					Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson); // виводимо текст повідомлення на екран
					BtcLogHelperBase.AddRecordLog("BtcBaseEntityEvents_MarkDeleted1C  ", "Error", res, UserConnection);
					BtcLogHelperBase.AddRecordLog("BtcBaseEntityEvents_MarkDeleted1C  ", jsonBPM, "", UserConnection);
				}
			}
		}
		catch (Exception ex)
		{
			BtcLogHelperBase.AddRecordLogEx("BtcBaseEntityEvents_MarkDeleted1C", ex, UserConnection);
			if (!string.IsNullOrWhiteSpace(jsonBPM)) BtcLogHelperBase.AddRecordLog("BtcBaseEntityEvents_MarkDeleted1C_Out  ", jsonBPM, "", UserConnection);
			if (!string.IsNullOrWhiteSpace(res) && res != "OK") BtcLogHelperBase.AddRecordLog("BtcBaseEntityEvents_MarkDeleted1C_Inc  ", res, "", UserConnection);
			var messageJson = JsonConvert.SerializeObject(new { message = ex.Message, userId = UserConnection.CurrentUser.Id });
			Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson); // виводимо текст повідомлення на екран
		}


	}
}