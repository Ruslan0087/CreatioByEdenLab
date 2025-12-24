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

using System.Runtime.Serialization;

using Btech;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using global::Common.Logging;
using Terrasoft.Sync;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcIntegrationMappingService
{
	private UserConnection UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped,
	ResponseFormat = WebMessageFormat.Json)]
	public string GetMappingIdsForSendingIds(string entityName, Guid[] recordIds)
	{
		string response = null;
		try
		{
			response = JsonConvert.SerializeObject(BtcIntegrationHelper.GetMappingIdsForSending(entityName, recordIds, UserConnection));
		}
		catch (Exception ex)
		{
			response = ex.Message + " || " + ex.StackTrace;
		}
		return response;
	}
}