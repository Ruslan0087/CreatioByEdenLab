using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using Terrasoft.Web.Common;
using Btech.MTSFER.ID3;
using global::Common.Logging;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcMTSFERID3Service : BaseService
{
    [OperationContract]
    [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
        RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
    public BtcMTSFERID3GetOrCreateUserResult GetOrCreateUser(
        string Email,
        string Surname,
        string GivenName,
        string MiddleName,
        string BirthDate,
        string MobilePhone,
        string Company,
        string jobCode)
    {
        var logger = LogManager.GetLogger("GetOrCreateUser Endpoint");
        var requestInfo = $"Method: POST, Endpoint: /0/rest/BtcMTSFERID3Service/GetOrCreateUser, " +
                  $"Parameters: Email={Email}, Surname={Surname}, GivenName={GivenName}, MiddleName={MiddleName}, BirthDate={BirthDate}, MobilePhone={MobilePhone}, " +
                  $"Company={Company}, jobCode={jobCode}";
        logger.Info(requestInfo);

        return new BtcMTSFERID3Helper(UserConnection).GetOrCreateUser(
			Email, Surname, GivenName, MiddleName, BirthDate, MobilePhone, Company, jobCode);
	}

    [OperationContract]
	[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
		RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	public BtcMTSFERID3GetLicenseResult GetUserLicense(string UserId, string ProductId, string BtcUcdType)
	{
        var logger = LogManager.GetLogger("GetUserLicense Endpoint");
        var requestInfo = $"Method: POST, Endpoint: /0/rest/BtcMTSFERID3Service/GetUserLicense, " +
                          $"Parameters: UserId={UserId}, ProductId={ProductId}, BtcUcdType={BtcUcdType}";
        logger.Info(requestInfo);

        return new BtcMTSFERID3Helper(UserConnection).GetUserLicense(UserId, ProductId, BtcUcdType);
	}

	[OperationContract]
	[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
		RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	public BtcMTSFERID3BaseResult SetLicenseLink(string Code, string Link)
	{
        return new BtcMTSFERID3Helper(UserConnection).SetLicenseLink(Code, Link);
	}

	[OperationContract]
	[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
		RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	public BtcMTSFERID3BaseResult ActivateLicense(string UserId, string Code, string ProductId, string ActivationDate)
	{
        return new BtcMTSFERID3Helper(UserConnection).ActivateLicense(UserId, Code, ProductId, ActivationDate);
	}

	[OperationContract]
	[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
		RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	public BtcMTSFERID3BaseResult VerifyEmailChange(string UserId)
	{
        return new BtcMTSFERID3Helper(UserConnection).VerifyEmailChange(UserId);
	}

	[OperationContract]
	[WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
		RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
	public BtcMTSFERID3BaseResult VerifyEmail(string UserId)
	{
		return new BtcMTSFERID3Helper(UserConnection).VerifyEmailChange(UserId);
	}
}
