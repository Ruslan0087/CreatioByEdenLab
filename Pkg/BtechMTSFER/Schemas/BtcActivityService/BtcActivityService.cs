using Btech.Base.Entities;
using Common.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.ServiceModel.Web;
using System.Text;
using Terrasoft.Common;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.Entities;
using Terrasoft.Web.Common;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcActivityService : BaseService
{
    [OperationContract]
    [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
        RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
    public BtcResponse ActivityRecordRightLevelDeny(Guid recordId, Guid ownerId)
    {
        var btcResponse = new BtcResponse { result = false };
        try
        {
            var userEntity = BtcEntityHelperBase.GetEntity("SysAdminUnit",
                new Dictionary<string, object>
                {
                    {"Contact", ownerId}
                }, new List<string>(), UserConnection);

            if (userEntity != null)
            {
                UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userEntity.PrimaryColumnValue,
                    EntitySchemaRecordRightOperation.Read, "Activity", recordId);
                UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userEntity.PrimaryColumnValue,
                    EntitySchemaRecordRightOperation.Edit, "Activity", recordId);
                UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userEntity.PrimaryColumnValue,
                    EntitySchemaRecordRightOperation.Delete, "Activity", recordId);
                btcResponse.result = true;
            }
            else
            {
                btcResponse.result = true;
            }
        }
        catch (Exception ex)
        {
            LogManager.GetLogger("Error").Error("BtcActivityRecordRightLevel_Error", ex);
            btcResponse.answer = ex.Message;
            return btcResponse;
        }
        return btcResponse;
    }

    public class BtcResponse
    {
        public bool result;
        public string answer;
    }
}
