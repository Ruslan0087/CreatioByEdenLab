 using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using System;

using Terrasoft.Web.Common;
using Btech.Base.Log;
using Btech.Base.Images;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcDateTimeServiceBase : BaseService
{

	[OperationContract]
	[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
		RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	public double GetServerTime()
	{
		return DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds;
	}

}