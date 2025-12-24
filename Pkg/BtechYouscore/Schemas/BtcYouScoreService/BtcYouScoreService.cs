using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using System;
using Terrasoft.Web.Common;
using Btech.Base.Log;
using Btech.Base.Images;
using Btech;
using Btech.YouControl;
using System.Reflection;
using Terrasoft.Common;
using Terrasoft.Core;
using Btech.Base.Entities;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcYouScoreService : BaseService
{
    public BtcYouScoreService(): base() {}

    public BtcYouScoreService(UserConnection userConnection): base(userConnection) { }

    [OperationContract]
    [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
        RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
    public virtual string CheckAccountByEDRPOU(Guid accountId)
    {
		try
		{
            UserConnection.LicHelper.CheckHasOperationLicense("BtcYouScoreConnector");
		} catch (LicException ex) {
			return ex.Message;
		}
        var accountEntity = BtcEntityHelperBase.GetEntity("Account", accountId, UserConnection);
        if (accountEntity == null)
            return "Account not found.";
        try
        {
            var edrpou = accountEntity.GetTypedColumnValue<string>("BtcEDRPOUCode");
            if (string.IsNullOrWhiteSpace(edrpou))
                throw new Exception("Empty EDRPOU");
            string paid = "Paid";
            var isPaid = (bool)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcIsPaid");
            if (!isPaid)
                paid = "notPaid";
            BtcYouscoreHelperBuilder builder = new BtcYouscoreHelperBuilder(paid);
            IYouscoreConnector connector = builder.CreateConnector(accountEntity, edrpou, UserConnection);

            return connector.CheckAccount();
        }
        catch (Exception ex)
        {
            return BtcYouScoreErrorHelper.ProcessError(ex, UserConnection, "BtcYouScoreService", "CheckAccountByEDRPOU");
        }
    }

    [OperationContract]
    [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
        RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
    public virtual string ExpressAnalysisByEDRPOU(Guid accountId)
    {
        try
		{
			UserConnection.LicHelper.CheckHasOperationLicense("BtcYouScoreConnector");
		} catch (LicException ex) {
			return ex.Message;
		}
        var accountEntity = BtcEntityHelperBase.GetEntity("Account", accountId, UserConnection);
        if (accountEntity == null)
            return "Account not found.";
        try
        {
            var edrpou = accountEntity.GetTypedColumnValue<string>("BtcEDRPOUCode");
            if (string.IsNullOrWhiteSpace(edrpou))
                throw new Exception("Empty EDRPOU");

            BtcYouscoreHelperBuilder builder = new BtcYouscoreHelperBuilder("Express");
            IYouscoreConnector connector = builder.CreateConnector(accountEntity, edrpou, UserConnection);

            return connector.CheckAccount();
        }
        catch (Exception ex)
        {
            return BtcYouScoreErrorHelper.ProcessError(ex, UserConnection, "BtcYouScoreService", "ExpressAnalysisByEDRPOU");
        }
    }

    [OperationContract]
    [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
        RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
    public virtual string ExpressAnalysisAggressorByEDRPOU(Guid accountId)
    {
        try
		{
			UserConnection.LicHelper.CheckHasOperationLicense("BtcYouScoreConnector");
		} catch (LicException ex) {
			return ex.Message;
		}
        var accountEntity = BtcEntityHelperBase.GetEntity("Account", accountId, UserConnection);
        if (accountEntity == null)
            return "Account not found.";
        try
        {
            var edrpou = accountEntity.GetTypedColumnValue<string>("BtcEDRPOUCode");
            if (string.IsNullOrWhiteSpace(edrpou))
                throw new Exception("Empty EDRPOU");

            BtcYouscoreHelperBuilder builder = new BtcYouscoreHelperBuilder("Agressor");
            IYouscoreConnector connector = builder.CreateConnector(accountEntity, edrpou, UserConnection);

            return connector.CheckAccount();
        }
        catch (Exception ex)
        {
            return BtcYouScoreErrorHelper.ProcessError(ex, UserConnection, "BtcYouScoreService", "ExpressAnalysisAggressorByEDRPOU");
        }
    }
}
