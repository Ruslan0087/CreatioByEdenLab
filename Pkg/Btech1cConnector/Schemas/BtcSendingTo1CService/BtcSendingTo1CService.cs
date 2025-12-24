using Btech;
using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Web;
using Terrasoft.Core;


[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcSendingTo1CService
{
	private UserConnection UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];

	[OperationContract]
	[WebInvoke(Method = "GET", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, ResponseFormat = WebMessageFormat.Json)]
	public string SendEntitiesTo1C(int batchSize)
	{
		var res = "OK";
		try
		{
			BtcSendingTo1CHelper.SendEntitiesTo1C(batchSize, UserConnection);
		}
		catch (Exception ex)
		{
			res = ex.Message + ex.StackTrace;
		}
		return res;
	}
}