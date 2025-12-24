using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System.Web;
using Btech.Base.Log;
using Btech.Base.Entities;

namespace Btech
{
	class BtcActiveDocumentIn1CHelper
	{
		public static string SetActiveDocumentIn1C(Guid recordId, string entityName, string formName, UserConnection UserConnection, string searchField = null, string documentType = null, string externalTable = null, Guid defaultMapping = default(Guid))
		{
			bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
			try
			{
				var owner = BtcEntityHelperBase.GetEntity("Contact", UserConnection.CurrentUser.ContactId, UserConnection)?.GetTypedColumnValue<string>("BtcGuid1C");
				if (string.IsNullOrWhiteSpace(owner))
				{
					return "Не найден пользователь 1С";
				}
				var recordEntity = BtcEntityHelperBase.GetEntity(entityName, recordId, UserConnection);
				if (recordEntity == null)
				{
					return "Не найден объект";
				}
				Guid mappingId = Guid.Empty;
				string Id1C;
				if (string.IsNullOrWhiteSpace(searchField) || string.IsNullOrWhiteSpace(recordEntity.GetTypedColumnValue<string>(searchField)))
				{
					mappingId = BtcIntegrationHelper.GetMappingIdsForSending(entityName, new Guid[] { recordId }, UserConnection).FirstOrDefault().Key;
					if (mappingId == Guid.Empty) mappingId = defaultMapping;
					var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(mappingId, UserConnection);
					if (string.IsNullOrWhiteSpace(newConfig.SearchField))
					{
						return "Не найдено поле идентификатора 1С";
					}
					documentType = newConfig.DocumentType1C["SetDataCode"];
					externalTable = newConfig.TableExternal;
					Id1C = recordEntity.GetTypedColumnValue<string>(newConfig.SearchField);
				}
				else
				{
					Id1C = recordEntity.GetTypedColumnValue<string>(searchField);
				}
				if (string.IsNullOrWhiteSpace(Id1C))
				{
					var toRevisit = new Dictionary<string, HashSet<Guid>>();
					Id1C = BtcShapingHelper.SetTo1CV2(recordId, mappingId, UserConnection, null, toRevisit);
					if (Id1C == "Stopped") return "Integration is stopped";
					else if (Id1C.Length >= 5 && Id1C.Substring(0, 5) == "Error") 
					{
						var result = Id1C.Substring(7);
						if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("BtcActiveDocumentIn1CHelper SetActiveDocumentIn1C", result, UserConnection);
						return result;
					}
					//recordEntity.SetColumnValue(newConfig.SearchField, Id1C);
					BtcSendingTo1CHelper.RevisitRecords(1000, toRevisit, UserConnection);
				}
				var sendingConfig = new { Owner = owner, Id = Id1C, DocumentType = documentType, Table = externalTable, Form = formName };
				using (WebReference_Main1C.WebServiceForBPM service = new WebReference_Main1C.WebServiceForBPM(UserConnection))
				{
					string BtcMain1CLogin = (string)SysSettings.GetValue(UserConnection, "BtcMain1CLogin");
					string BtcMain1CPass = (string)SysSettings.GetValue(UserConnection, "BtcMain1CPass");

					service.SoapVersion = System.Web.Services.Protocols.SoapProtocolVersion.Soap12;
					service.Credentials = new System.Net.NetworkCredential(BtcMain1CLogin, BtcMain1CPass);
					var jsonBPM = JsonConvert.SerializeObject(sendingConfig, Formatting.Indented);
					if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLog(jsonBPM, UserConnection);
					var json1c = service.CallOperation("SendActive", jsonBPM);
				}
				return "OK";
			}
			catch (Exception ex)
			{
				if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("BtcActiveDocumentIn1CHelper SetActiveDocumentIn1C", ex, UserConnection);
				return ex.Message + ex.StackTrace;
			}
		}
	}
}
