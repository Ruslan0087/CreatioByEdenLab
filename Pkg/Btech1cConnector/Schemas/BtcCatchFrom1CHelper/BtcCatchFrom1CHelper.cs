using System;
using System.Net;
using System.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Data;
using System.IO;
using System.Web;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;

using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Store;
using Terrasoft.Configuration.ReportService;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


using global::Common.Logging;
using Terrasoft.Sync;
using Btech;
using Btech.Base.Log;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcCatchFrom1C
{

	private UserConnection UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string Catch(string json)
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		
		try
		{	
			Dictionary<string, Object> MainDic = new Dictionary<string, Object>();
			
			byte[] buffer = Convert.FromBase64String(json);
			json = Encoding.UTF8.GetString(buffer);
			
				if (json.Substring(0,1) != "{")
				{
					json = json.Remove(0, 1);
				}
						
			JObject jO = JObject.Parse(json);
			var dColumns = jO.Properties().ToArray().ToDictionary(x => x.Name, x => x.Value.ToString());
			foreach (var item in dColumns)
			{	
				
				string Table = jO.Properties().ToArray()[0].Name;
				var tValue = jO[item.Key];
				var arrV = JToken.Parse(tValue.ToString()).AsEnumerable().ToArray();
				int arrVCount = arrV.Count();
				foreach (var jToken in arrV)
				{
					DistributionDate(Table,jToken);
				}
			}
			res = "OK";
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C)
			{
				BtcLogHelperBase.AddRecordLogEx("Catch  ", ex, UserConnection);
				BtcLogHelperBase.AddRecordLog("Catch", json, UserConnection);
			}
			
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}
		
		return res;
	}
		
	public static void DistributionDate(string Table, JToken jToken){
		
		switch (Table)
		{
			case "Test":
				Test(jToken);
				break;
		}
	}
	
	public static void Test(JToken jToken)
	{
		/*
		var userConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];
		
		Dictionary<string, string> MapFor1C = new Dictionary<string, string>();
		Dictionary<string, string> MapForDic = new Dictionary<string, string>();
		Dictionary<string, string> DefaultValueDic = new Dictionary<string, string>();
		BtcMappingFor1C.SetContractFrom1C_UPP1CMapping(MapFor1C,MapForDic,DefaultValueDic);

		Btech.BtcEntityHelper.AddRecordFrom1CDictonary("Contract", jToken, MapFor1C, MapForDic, DefaultValueDic, userConnection , null , "BtcNumberIn1C");
		*/
	}	




}
