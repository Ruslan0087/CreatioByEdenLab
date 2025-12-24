using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using System.Collections.Generic;
using System;
using Terrasoft.Web.Common;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Configuration;
using Btech.Base.Entities;
using Common.Logging;

[ServiceContract]
[AspNetCompatibilityRequirements(RequirementsMode = AspNetCompatibilityRequirementsMode.Required)]
public class BtcYouScoreServiceMTSFER : BaseService
{
    public BtcYouScoreServiceMTSFER() : base() { }

    public BtcYouScoreServiceMTSFER(UserConnection userConnection) : base(userConnection) { }

    [OperationContract]
    [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
        RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
    public string MTSFERCheckAccountByEDRPOU(Guid accountId)
    {
        LogManager.GetLogger("BtcYouScoreServiceMTSFER").Info("MTSFERCheckAccountByEDRPOU called");

        var accountEntity = BtcEntityHelperBase.GetEntity("Account", accountId, UserConnection);
        var updateDate = accountEntity.GetTypedColumnValue<DateTime>("BtcUpdateInformationDate");
        bool canUpdate;
        string errorMessage;
        if (updateDate == default)
        {
            errorMessage = UserConnection.GetLocalizableString("BtcYouScoreServiceMTSFER", "BtcPermissionError");
            canUpdate = CheckPermission();
        }
        else
        {
            errorMessage = UserConnection.GetLocalizableString("BtcYouScoreServiceMTSFER", "BtcUpdateDateNotEmpty");
            canUpdate = CheckPermissionForBulkRequest();
        }

        if (canUpdate)
        {
            var youScoreService = new BtcYouScoreService();
            try
            {
                return youScoreService.CheckAccountByEDRPOU(accountId);
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("Error__BtcYouScoreServiceMTSFER_MTSFERCheckAccountByEDRPOU", ex);
                if (ex.Message.Contains("(404)"))
                {
                    return "Контрагента с таким кодом не існує або інформація відсутня.";
                }

                if (ex.Message.Contains("(400)"))
                {
                    return "Помилка при отриманні даних. Перевірте правильність коду ЄДРПОУ, та спробуйте повторити запит через декілька хвилин.";
                }

                return "Невідома помилка.";
            }
        }

        return errorMessage;
    }

    [OperationContract]
    [WebInvoke(Method = "POST", BodyStyle = WebMessageBodyStyle.Wrapped,
        RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
    public string MTSFERCheckAccountsByEDRPOU(Guid[] accountsId)
    {
        LogManager.GetLogger("BtcYouScoreServiceMTSFER").Info("MTSFERCheckAccountsByEDRPOU called");
        
        if (CheckPermissionForBulkRequest())
        {
            var youScoreService = new BtcYouScoreService(UserConnection);
            foreach (var id in accountsId)
            {
                try
                {
                    youScoreService.CheckAccountByEDRPOU(id);
                }
                catch (Exception)
                {
                    return UserConnection.GetLocalizableString("BtcYouScoreServiceMTSFER", "BtcUpdatingInformationError");
                }
            }
            return UserConnection.GetLocalizableString("BtcYouScoreServiceMTSFER", "BtcBulkRequestSuccessfully");
        }

        return UserConnection.GetLocalizableString("BtcYouScoreServiceMTSFER", "BtcPermissionError");
    }

    public bool CheckPermissionForBulkRequest()
    {
        return BtcEntityHelperBase.GetEntities("SysUserInRole",
            new Dictionary<string, object>
            {
                { "SysUser", UserConnection.CurrentUser.Id},
                { "SysRole", new RightGroupFilterOperand
                    {
                        LogicalOperation = LogicalOperationStrict.Or,
                        Filters = new Dictionary<string, object>
                        {
                            { "SysRole", new[]
                                {
                                    new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "068bfab2-fd44-42bf-8f12-1f79b698a744" },//Клієнтський сервіс. Бух. група
									new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "83a43ebc-f36b-1410-298d-001e8c82bcad" },//сисАдмін
									new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "74740805-8a28-454c-a9a1-18229289581f" } //Аналітик
								}
                            }
                        }
                    }
                }
            }, UserConnection).IsNotEmpty();
    }

    public bool CheckPermission()
    {
        return BtcEntityHelperBase.GetEntities("SysUserInRole",
            new Dictionary<string, object>
            {
                { "SysUser", UserConnection.CurrentUser.Id},
                { "SysRole", new RightGroupFilterOperand
                    {
                        LogicalOperation = LogicalOperationStrict.Or,
                        Filters = new Dictionary<string, object>
                        {
                            { "SysRole", new[]
                                {
                                    new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "068bfab2-fd44-42bf-8f12-1f79b698a744" },//Клієнтський сервіс. Бух. група
									new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "83a43ebc-f36b-1410-298d-001e8c82bcad" },//сисАдмін
									new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "74740805-8a28-454c-a9a1-18229289581f" }, //Аналітик
									new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "63a3b41f-ff47-4404-8e43-981e381019f5"}  //Менеджери з продажів
								}
                            }
                        }
                    }
                }
            }, UserConnection).IsNotEmpty();
    }
}
