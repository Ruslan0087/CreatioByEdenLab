using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using System;

using Terrasoft.Web.Common;
using Btech.Base.Log;
using Btech.Base.Images;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcImageServiceBase : BaseService
{

	[OperationContract]
	[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
		RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	public BtcImageServiceBaseResult CopyImage(Guid imageId)
	{
		BtcImageServiceBaseResult res;
		try
		{
			res = new BtcImageServiceBaseResult { Success = true, ResultString = BtcImageHelperBase.CopyImage(imageId, UserConnection).ToString() } ;
		}
		catch (Exception ex)
		{
			BtcLogHelperBase.AddRecordLogEx("Error__BtcBillingService_StartBillingFromActivity  ", ex, UserConnection);
			res = new BtcImageServiceBaseResult { Success = false, ResultString = ex.Message + " StackTrace " + ex.StackTrace };
		}
		return res;
	}

	public class BtcImageServiceBaseResult
	{
		public string ResultString { get; set; }

		public bool Success { get; set; }
	}

}