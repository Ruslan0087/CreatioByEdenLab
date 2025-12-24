using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Btech.Base.Entities;
using Terrasoft.Nui.ServiceModel.DataContract;
using Terrasoft.Common.Json;
using Terrasoft.Nui.ServiceModel.Extensions;
using Terrasoft.Common;
using Terrasoft.Core.Configuration;
using Common.Logging;

public class BtcActivityHelper
{
    public UserConnection UserConnection { get; }

    public BtcActivityHelper(UserConnection userConnection)
    {
        UserConnection = userConnection;
    }

    public void ChangeOwnerInActivitiesBySelect(Guid[] selectedRecords, Guid ownerId, DateTime newDate)
    {
        var hour = 0;
        var minute = 0;
        var defaultTimeInActivity = (DateTime)SysSettings.GetValue(UserConnection, "BtcDefaultTimeInActivity");
        if (defaultTimeInActivity != default)
        {
            hour = defaultTimeInActivity.Hour;
            minute = defaultTimeInActivity.Minute;
        }
        var andMinute = minute + 5;
        var ownerEnt = BtcEntityHelperBase.GetEntity("Contact", ownerId, UserConnection);
        if (ownerEnt == null)
        {
            return;
        }

        foreach (var selectedRecord in selectedRecords)
        {
            var activity = BtcEntityHelperBase.GetEntity("Activity", selectedRecord, UserConnection);
            if (activity is null)
            {
                continue;
            }

            var oldOwnerId = activity.GetTypedColumnValue<Guid>("OwnerId");
            var issuedManager = activity.GetTypedColumnValue<bool>("BtcIssuedManager");
            activity.UseAdminRights = false;
            activity.SetColumnValue("OwnerId", ownerId);
            activity.SetColumnValue("BtcIssuedManager", false);
            if (newDate != default)
            {
                activity.SetColumnValue("StartDate", newDate.AddHours(hour).AddMinutes(minute));
                activity.SetColumnValue("DueDate", newDate.AddHours(hour).AddMinutes(andMinute));
            }
            activity.Save(false);
            if (issuedManager)
            {
                RemoveSchemaRecordRightsFromHeadOfManager("Activity", selectedRecord, oldOwnerId);
            }
            var leadId = activity.GetTypedColumnValue<Guid>("LeadId");
            if (leadId != Guid.Empty)
            {
                var lead = BtcEntityHelperBase.GetEntity("Lead", leadId, UserConnection);
                if (lead != null)
                {
                    var oldLeadOwnerId = lead.GetTypedColumnValue<Guid>("OwnerId");
                    lead.SetColumnValue("OwnerId", ownerId);
                    lead.Save(false);
                    RemoveSchemaRecordRightsFromHeadOfManager("Lead", leadId, oldLeadOwnerId);
                }
            }
            var orderId = activity.GetTypedColumnValue<Guid>("OrderId");
            var orderInActivity = BtcEntityHelperBase.GetEntity("Order",
                new Dictionary<string, object>
                {
                    {"Owner", oldOwnerId},
                    {"Id", orderId},
                    {"PaymentStatus", new RightGroupFilterOperand
                        {
                            LogicalOperation = LogicalOperationStrict.Or,
                            Filters = new Dictionary<string, object>
                            {
                                { "PaymentStatus", new[]
                                    {
                                        new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "448d1338-d3a5-4fd4-9a6e-769403f89896" },//Очікування оплати
                                        new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "a2f17c7b-956b-47c8-9ea5-b545b74a26f6" },//Оплачено частково
                                        new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "bfe38d3d-bd57-48d7-a2d7-82435cd274ca" } //Заплановано
                                    }
                                }
                            }
                        }
                    }
                }, UserConnection);
            if (orderInActivity != null)
            {
                var oldOrderOwnerId = orderInActivity.GetTypedColumnValue<Guid>("OwnerId");
                orderInActivity.SetColumnValue("OwnerId", ownerId);
                orderInActivity.Save(false);

                DeleteReadRight("Order", orderId, oldOrderOwnerId);
                SetActivityOwnerRightLevel("Order", orderId, ownerId);
            }
        }

        var title = $"Відповідального змінено успішно в {selectedRecords.Length} активностях.";
        Btech.Base.Reminding.BtcRemindingHelperBase.CreateReminding(title, title, ownerEnt, new List<Guid> { UserConnection.CurrentUser.ContactId }, UserConnection);
    }

    public void ChangeOwnerInActivitiesByFilter(string esqSerialized, Guid ownerId, DateTime newDate)
    {
        var hour = 0;
        var minute = 0;
        var defaultTimeInActivity = (DateTime)SysSettings.GetValue(UserConnection, "BtcDefaultTimeInActivity");
        if (defaultTimeInActivity != default)
        {
            hour = defaultTimeInActivity.Hour;
            minute = defaultTimeInActivity.Minute;
        }
        var andMinute = minute + 5;
        var ownerEnt = BtcEntityHelperBase.GetEntity("Contact", ownerId, UserConnection);
        if (ownerEnt == null)
        {
            return;
        }

        var selectQuery = Json.Deserialize<SelectQuery>(esqSerialized);
        var sourceEsq = selectQuery.BuildEsq(UserConnection);
        sourceEsq.AddAllSchemaColumns();
        var selectedRecords = sourceEsq.GetEntityCollection(UserConnection);

        foreach (var activity in selectedRecords)
        {
            var oldOwnerId = activity.GetTypedColumnValue<Guid>("OwnerId");
            var issuedManager = activity.GetTypedColumnValue<bool>("BtcIssuedManager");
            activity.UseAdminRights = false;
            activity.SetColumnValue("OwnerId", ownerId);
            activity.SetColumnValue("BtcIssuedManager", false);
            if (newDate != default)
            {
                activity.SetColumnValue("StartDate", newDate.AddHours(hour).AddMinutes(minute));
                activity.SetColumnValue("DueDate", newDate.AddHours(hour).AddMinutes(andMinute));
            }
            activity.Save(false);

            if (issuedManager)
            {
                RemoveSchemaRecordRightsFromHeadOfManager("Activity", activity.PrimaryColumnValue, oldOwnerId);
            }
            var leadId = activity.GetTypedColumnValue<Guid>("LeadId");
            if (leadId != Guid.Empty)
            {
                var lead = BtcEntityHelperBase.GetEntity("Lead", leadId, UserConnection);
                if (lead != null)
                {
                    var oldLeadOwnerId = lead.GetTypedColumnValue<Guid>("OwnerId");
                    lead.SetColumnValue("OwnerId", ownerId);
                    lead.Save(false);
                    RemoveSchemaRecordRightsFromHeadOfManager("Lead", leadId, oldLeadOwnerId);
                }
            }
            var orderId = activity.GetTypedColumnValue<Guid>("OrderId");
            var orderInActivity = BtcEntityHelperBase.GetEntity("Order",
                new Dictionary<string, object>
                {
                    {"Owner", oldOwnerId},
                    {"Id", orderId},
                    {"PaymentStatus", new RightGroupFilterOperand
                        {
                            LogicalOperation = LogicalOperationStrict.Or,
                            Filters = new Dictionary<string, object>
                            {
                                { "PaymentStatus", new[]
                                    {
                                        new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "448d1338-d3a5-4fd4-9a6e-769403f89896" },//Очікування оплати
		    				        	new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "a2f17c7b-956b-47c8-9ea5-b545b74a26f6" },//Оплачено частково
		    				        	new RightFilterOperand { ComparisonType = FilterComparisonType.Equal, Value = "bfe38d3d-bd57-48d7-a2d7-82435cd274ca" } //Заплановано
		    				        }
                                }
                            }
                        }
                    }
                }, UserConnection);
            if (orderInActivity != null)
            {
                var oldOrderOwnerId = orderInActivity.GetTypedColumnValue<Guid>("OwnerId");
                orderInActivity.SetColumnValue("OwnerId", ownerId);
                orderInActivity.Save(false);

                DeleteReadRight("Order", orderId, oldOrderOwnerId);
                SetActivityOwnerRightLevel("Order", orderId, ownerId);
            }
        }
        var title = $"Відповідального змінено успішно в {selectedRecords.Count()} активностях.";
        Btech.Base.Reminding.BtcRemindingHelperBase.CreateReminding(title, title, ownerEnt, new List<Guid> { UserConnection.CurrentUser.ContactId }, UserConnection);
    }

    public void RemoveSchemaRecordRightsFromHeadOfManager(string schemaName, Guid recordId, Guid contactManagerId)
    {
        var contactManagerEntity = BtcEntityHelperBase.GetEntity("Contact", contactManagerId,
            new List<string> { "Id", "BtcSalesGroupHead"/*Керівник групи продажу*/, "BtcSalesDirectionHead"/*Керівник напряму продажу*/}, UserConnection, false, false);
        if (contactManagerEntity != null && recordId != Guid.Empty)
        {
            var salesGroupHeadId = contactManagerEntity.GetTypedColumnValue<Guid>("BtcSalesGroupHeadId");
            var salesDirectionHeadId = contactManagerEntity.GetTypedColumnValue<Guid>("BtcSalesDirectionHeadId");
            if (salesGroupHeadId != Guid.Empty)
            {
                var salesGroupHeadUserEntity = BtcEntityHelperBase.GetLastEntity("SysAdminUnit",
                    new Dictionary<string, object>
                    {
                        {"Contact", salesGroupHeadId}
                    }, new List<string> { "Id" }, UserConnection, false, false);
                if (salesGroupHeadUserEntity != null)
                {
                    SchemaDeleteRights(schemaName, recordId, salesGroupHeadUserEntity.PrimaryColumnValue);
                }
            }
            if (salesDirectionHeadId != Guid.Empty)
            {
                var salesDirectionHeadUserEntity = BtcEntityHelperBase.GetLastEntity("SysAdminUnit",
                    new Dictionary<string, object>
                    {
                        {"Contact", salesDirectionHeadId}
                    }, new List<string> { "Id" }, UserConnection, false, false);
                if (salesDirectionHeadUserEntity != null)
                {
                    SchemaDeleteRights(schemaName, recordId, salesDirectionHeadUserEntity.PrimaryColumnValue);
                }
            }
        }
    }

    private void DeleteReadRight(string schemaName, Guid recordId, Guid userContactId)
    {
        try
        {
            var userEntity = BtcEntityHelperBase.GetEntities("SysAdminUnit",
                new Dictionary<string, object>
                {
                    {"Contact", userContactId}
                }, new List<string> { "Id" }, UserConnection, false, false).FirstOrDefault();
            if (userEntity != null && userEntity.PrimaryColumnValue != new Guid("7f3b869f-34f3-4f20-ab4d-7480a5fdf647"))//Supervisor
            {
                UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userEntity.PrimaryColumnValue,
                    EntitySchemaRecordRightOperation.Read, schemaName, recordId);
            }
        }
        catch (Exception ex)
        {
            LogManager.GetLogger("Error").Error("BtcActivityHelper.DeleteReadRight.Error", ex);
        }
    }

    private void SetActivityOwnerRightLevel(string schemaName, Guid recordId, Guid contactId)
    {
        try
        {
            var userEntity = BtcEntityHelperBase.GetEntities("SysAdminUnit",
                new Dictionary<string, object>
                {
                    { "Contact", contactId }
                }, new List<string> { "Id" }, UserConnection, false, false).FirstOrDefault();
            if (userEntity != null && userEntity.PrimaryColumnValue != new Guid("7f3b869f-34f3-4f20-ab4d-7480a5fdf647"))
            {
                UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(userEntity.PrimaryColumnValue, schemaName,
                    recordId, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Allow);
            }
        }
        catch (Exception ex)
        {
            LogManager.GetLogger("Error").Error("BtcActivityHelper.SetActivityOwnerRightLevel.Error", ex);
        }
    }

    private void SchemaDeleteRights(string schemaName, Guid recordId, Guid userId)
    {
        UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userId,
            EntitySchemaRecordRightOperation.Read, schemaName, recordId);
        UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userId,
            EntitySchemaRecordRightOperation.Edit, schemaName, recordId);
        UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userId,
            EntitySchemaRecordRightOperation.Delete, schemaName, recordId);
    }
}
