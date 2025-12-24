using Btech;
using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Web;
using Terrasoft.Core;


[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcActiveDocumentIn1CService
{
	private UserConnection UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];

	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, ResponseFormat = WebMessageFormat.Json)]
	public string SetActiveDocumentIn1C(Guid recordId, string entityName, string formName)
	{
		string res;
		try
		{
			res = BtcActiveDocumentIn1CHelper.SetActiveDocumentIn1C(recordId, entityName, formName, UserConnection);
		}
		catch (Exception ex)
		{
			res = ex.Message + ex.StackTrace;
		}
		return res;
	}
	
	[OperationContract]
	[WebInvoke(Method = "POST", RequestFormat = WebMessageFormat.Json, BodyStyle = WebMessageBodyStyle.Wrapped, ResponseFormat = WebMessageFormat.Json)]
	public string SetActiveDocumentIn1CManually(Guid recordId, string entityName, string formName, string searchField, string documentType, string externalTable)
	{
		string res;
		try
		{
			res = BtcActiveDocumentIn1CHelper.SetActiveDocumentIn1C(recordId, entityName, formName, UserConnection, searchField, documentType, externalTable);
		}
		catch (Exception ex)
		{
			res = ex.Message + ex.StackTrace;
		}
		return res;
	}
}