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
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Добавить для логгирования
using global::Common.Logging;
using Terrasoft.Sync;
using Btech;
using Btech.Base.Log;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcServiceFor1C
{
	//Не рекомендується робити статичним!!!
	private UserConnection UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];
	
		
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string ShapingAccount(string Id)
	{
		string res = "";
		res = BtcShapingHelper.ShapingAccountTo1C(Id,UserConnection);
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string ServiceCurrencyFrom1C(string Top)
	{
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		try
		{
			res = Btech.BtcHelper1C.CurrencyFrom1C(Top);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("CurrencyFrom1C  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string ServiceAccountFrom1C(string Top)
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		try
		{
			res = Btech.BtcHelper1C.AccountFrom1C(Top);
			res = Btech.BtcHelper1C.OrganizationFrom1C(Top);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("AccountFrom1C  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}	
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string ServiceUserFrom1C(string Top)
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		try
		{
			res = Btech.BtcHelper1C.UserFrom1C(Top);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("UserFrom1C  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string ServiceOrderFrom1C(string Top)
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		
		try
		{
			res = Btech.BtcHelper1C.OrderFrom1C(Top);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__ServiceOrderFrom1C  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string GetFrom1C(string Top, Guid mappingId)
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		
		try
		{
			res = Btech.BtcHelper1C.GetFrom1CV2(Top, mappingId, UserConnection);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__GetFrom1C  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string GetSpecificFrom1C(Guid mappingId, string[] recordIds)
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		
		try
		{
			res = Btech.BtcHelper1C.GetSpecific1CFrom1CV2(mappingId, recordIds, UserConnection);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__GetSpecificFrom1C  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string GetStatus()
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		
		try
		{
			res = Btech.BtcHelper1C.Status;
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__GetStatus  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string SetSpecificTo1C(Guid mappingId, Guid recordId)
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		
		try
		{
			res = Btech.BtcShapingHelper.SetTo1CV2(recordId, mappingId, UserConnection);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__SetSpecificTo1C  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string SetSpecificChildrenTo1C(Guid mappingId, Guid recordId, string childrenTable, string parentColumn, Dictionary<string, List<(bool isGuid, object value)>> equalsFilters)
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		
		try
		{
			res = Btech.BtcShapingHelper.SetSpecificChildrenTo1C(recordId, mappingId, childrenTable, parentColumn, equalsFilters, UserConnection);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__SetSpecificChildrenTo1C  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string TriggerProcess1CQueueByLastSyncDate()
	{	
		bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
		string res = "";
		
		try
		{
			res = Btech.BtcHelper1C.Process1CQueueByLastSyncDate(UserConnection);
		}
		catch (Exception ex)
		{
			if(isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__TriggerProcess1CQueueByLastSyncDate  ", ex, UserConnection);
			res = ex.Message + " StackTrace " + ex.StackTrace;
		}	
		return res;
	}
}