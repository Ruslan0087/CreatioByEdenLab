using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Factories;
using Terrasoft.Core.Process;
using Terrasoft.Configuration.ESN;
using Btech.Base.Entities;
using Common.Logging;
using Terrasoft.Core;

// ReSharper disable once CheckNamespace
namespace Terrasoft.Configuration
{
    public partial class Activity_BtechMTSFEREventsProcess<TEntity>
    {
        public override bool OnActivitySaving(ProcessExecutingContext context)
        {
            var isBaseSavingSuccess = base.OnActivitySaving(context);
            if (isBaseSavingSuccess && Entity.GetTypedColumnValue<Guid>("TypeId") == ActivityConsts.EmailTypeUId)
            {
                var caseValue = Entity.GetTypedColumnValue<Guid>("CaseId");
                var caseOldValue = Entity.GetTypedOldColumnValue<Guid>("CaseId");
                if (caseValue != Guid.Empty && caseValue != caseOldValue)
                {
                    var notifier = new EmailMessageNotifier(Entity, UserConnection);
                    var listener = new CaseMessageListener(UserConnection);
                    listener.Update(notifier);
                }
            }
            return isBaseSavingSuccess;
        }

        public void SetToESNAboutChangeColumn(Entity currentEntity, string message)
        {
            var messageRedactor = ClassFactory.Get<IEsnMessageRedactor>();
            var esnMessage = new EsnWriteMessageDTO
            {
                SchemaUId = currentEntity.Schema.UId,
                EntityId = currentEntity.PrimaryColumnValue,
                Message = message
            };
            messageRedactor.PostMessage(esnMessage);
        }

        public void BtcOnSaving()
        {
            var changedColumnValues = Entity.GetChangedColumnValues().ToList();
            if (changedColumnValues.Exists(x => x.Name == "BtcIsArchival"))
            {
                var isArchival = Entity.GetTypedColumnValue<bool>("BtcIsArchival");
                Entity.SetColumnValue("RecordInactive", isArchival);
            }
            try
            {
                Entity.LoadLookupDisplayValues();
                var activityKindId = Entity.GetTypedColumnValue<Guid>("BtcActivityKindId");
                var issuedManager = Entity.GetTypedColumnValue<bool>("BtcIssuedManager");

                if (changedColumnValues.Exists(x => x.Name == "BtcResultTypeId" || x.Name == "BtcCallResultId"))
                {
                    var newBtcResultType = Entity.GetTypedColumnValue<Guid>("BtcResultTypeId");
                    var newBtcCallResult = Entity.GetTypedColumnValue<Guid>("BtcCallResultId");
                    if (newBtcResultType != Guid.Empty && newBtcCallResult != Guid.Empty)
                    {
                        Entity.SetColumnValue("StatusId", new Guid("4bdbb88f-58e6-df11-971b-001d60e938c6"));//Завершена
                    }
                }
                if (changedColumnValues.Exists(x => x.Name == "BtcMcferCampaignId"))
                {
                    var campaignId = Entity.GetTypedColumnValue<Guid>("BtcMcferCampaignId");
                    if (campaignId == Guid.Empty)
                    {
                        Entity.SetColumnValue("BtcCampaniaText", "");
                    }
                    else
                    {
                        var campaignEnt = BtcEntityHelperBase.GetEntity("BtcMcferCampaign", campaignId, new List<string> { "Id", "BtcName" }, UserConnection, false, false);
                        if (campaignEnt != null)
                        {
                            Entity.SetColumnValue("BtcCampaniaText", campaignEnt.GetTypedColumnValue<string>("BtcName"));
                        }
                    }
                }
                if (changedColumnValues.Exists(x => x.Name == "Id"))
                {
                    return;
                }

                if (changedColumnValues.Exists(x => x.Name == "StartDate"))
                {
                    var newStartDate = Entity.GetTypedColumnValue<DateTime>("StartDate");
                    var oldStartDate = Entity.GetTypedOldColumnValue<DateTime>("StartDate");
                    var message = $"Запланований час дзвінка змінено з: {oldStartDate}, на: {newStartDate}";
                    SetToESNAboutChangeColumn(Entity, message);
                }
                if (changedColumnValues.Exists(x => x.Name == "OwnerId"))
                {
                    var newOwnerName = Entity.GetColumnDisplayValue(Entity.Schema.Columns.GetByName("Owner"));
                    var oldOwner = Entity.GetTypedOldColumnValue<Guid>("OwnerId");
                    var oldOwnerEnt = BtcEntityHelperBase.GetEntity("Contact", oldOwner, new List<string> { "Id", "Name" }, UserConnection, false, false);

                    if (oldOwnerEnt != null)
                    {
                        var message = $"Відповідального змінено з: {oldOwnerEnt.GetTypedOldColumnValue<string>("Name")}, на: {newOwnerName}";
                        SetToESNAboutChangeColumn(Entity, message);
                    }
                }
                if (changedColumnValues.Exists(x => x.Name == "BtcResultTypeId"))
                {
                    var newBtcResultTypeName = Entity.GetColumnDisplayValue(Entity.Schema.Columns.GetByName("BtcResultType"));
                    var oldBtcResultType = Entity.GetTypedOldColumnValue<Guid>("BtcResultTypeId");
                    var oldResultTypeEnt = BtcEntityHelperBase.GetEntity("BtcResultTypeLookup", oldBtcResultType, new List<string> { "Id", "Name" }, UserConnection, false, false);

                    if (oldResultTypeEnt != null)
                    {
                        var message = $"Тип результату дзвінка змінено з: {oldResultTypeEnt.GetTypedOldColumnValue<string>("Name")}, на: {newBtcResultTypeName}";
                        SetToESNAboutChangeColumn(Entity, message);
                    }
                }
                if (changedColumnValues.Exists(x => x.Name == "BtcCallResultId"))
                {
                    var newBtcCallResultName = Entity.GetColumnDisplayValue(Entity.Schema.Columns.GetByName("BtcCallResult"));
                    var oldBtcCallResult = Entity.GetTypedOldColumnValue<Guid>("BtcCallResultId");
                    var oldResultTypeEnt = BtcEntityHelperBase.GetEntity("BtcCallResultLookup", oldBtcCallResult, new List<string> { "Id", "Name" }, UserConnection, false, false);

                    if (oldResultTypeEnt != null)
                    {
                        var message = $"Результат дзвінка змінено з: {oldResultTypeEnt.GetTypedOldColumnValue<string>("Name")}, на: {newBtcCallResultName}";
                        SetToESNAboutChangeColumn(Entity, message);
                    }
                }
                if (changedColumnValues.Exists(x => x.Name == "OwnerId"))
                {
                    var ownerId = Entity.GetTypedColumnValue<Guid>("OwnerId");
                    var activityResultTypeId = Entity.GetTypedColumnValue<Guid>("BtcResultTypeId");
                    var activityCallResultId = Entity.GetTypedColumnValue<Guid>("BtcCallResultId");
                    if (ownerId != Guid.Empty && !issuedManager)
                    {
                        needDeleteOwnerRight = true;
                    }
                    else if (ownerId != Guid.Empty && issuedManager &&
                             activityResultTypeId == Guid.Empty &&
                             activityCallResultId == Guid.Empty)
                    {
                        var ownerOldId = Entity.GetTypedOldColumnValue<Guid>("OwnerId");
                        if (ownerOldId != Guid.Empty)
                        {
                            DeleteRight(Entity.PrimaryColumnValue, ownerOldId);
                        }
                        SetActivityOwnerRightLevel(Entity.PrimaryColumnValue, ownerId);
                    }
                }
                if (changedColumnValues.Exists(x => x.Name == "BtcResultTypeId")
                   && issuedManager
                   && Entity.GetTypedColumnValue<Guid>("BtcResultTypeId") == new Guid("96512bf1-81ed-4b61-a545-7d28f141ba2a"))//Закрито системою
                {
                    var ownerId = Entity.GetTypedColumnValue<Guid>("OwnerId");
                    if (ownerId != Guid.Empty)
                    {
                        DeleteRight(Entity.PrimaryColumnValue, ownerId);
                    }
                }

                if (changedColumnValues.Exists(x => x.Name == "BtcIssuedManager")
                    && issuedManager
                    && activityKindId == new Guid("d0105919-2301-4838-affa-666b21c69714"))//Нова
                {
                    var leadId = Entity.GetTypedColumnValue<Guid>("LeadId");
                    var ownerId = Entity.GetTypedColumnValue<Guid>("OwnerId");
                    if (leadId != Guid.Empty && ownerId != Guid.Empty)
                    {
                        var leadEntity = BtcEntityHelperBase.GetEntity("Lead", leadId, new List<string> { "Id", "BtcLeadCampaign" }, UserConnection, false, false);
                        var campainId = leadEntity.GetTypedColumnValue<Guid>("BtcLeadCampaignId");
                        var managerEntity = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                            new Dictionary<string, object>
                            {
                                { "BtcManagerInCampania",  ownerId },
                                { "BtcBtcMcferCampaign", campainId }
                            }, new List<string>(), UserConnection).FirstOrDefault();
                        if (managerEntity != null)
                        {
                            var factCount = managerEntity.GetTypedColumnValue<int>("BtcFactPutIntoWork");
                            managerEntity.SetColumnValue("BtcFactPutIntoWork", factCount + 1);
                            managerEntity.Save(false);
                        }
                    }
                }
                if (changedColumnValues.Exists(x => x.Name == "BtcIssuedManager")
                    && issuedManager
                    && activityKindId == new Guid("69fb6777-dd28-479a-a344-403683955bad"))//Перезвон
                {
                    var leadId = Entity.GetTypedColumnValue<Guid>("LeadId");
                    var ownerId = Entity.GetTypedColumnValue<Guid>("OwnerId");
                    if (leadId != Guid.Empty && ownerId != Guid.Empty)
                    {
                        var leadEntity = BtcEntityHelperBase.GetEntity("Lead", leadId, new List<string> { "Id", "BtcLeadCampaign" }, UserConnection, false, false);
                        var campainId = leadEntity.GetTypedColumnValue<Guid>("BtcLeadCampaignId");
                        var managerEntity = BtcEntityHelperBase.GetEntities("BtcManagersInCampania",
                            new Dictionary<string, object>
                            {
                                { "BtcManagerInCampania",  ownerId },
                                { "BtcBtcMcferCampaign", campainId }
                            }, new List<string>(), UserConnection).FirstOrDefault();
                        if (managerEntity != null)
                        {
                            var factCount = managerEntity.GetTypedColumnValue<int>("BtcChimeCallPerDay");
                            managerEntity.SetColumnValue("BtcChimeCallPerDay", factCount + 1);
                            managerEntity.Save(false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("Activity_BtcOnSaving", ex);
            }
        }

        public virtual void BtcOnSaved()
        {
            if (needDeleteOwnerRight)
            {
                DeleteRight(Entity.PrimaryColumnValue, Entity.GetTypedColumnValue<Guid>("OwnerId"));
            }
        }

        public virtual void BtcInserted()
        {
            var recordId = Entity.PrimaryColumnValue;
            var categoryId = Entity.GetTypedColumnValue<Guid>("ActivityCategoryId");
            var ownerId = Entity.GetTypedColumnValue<Guid>("OwnerId");
            var authorId = Entity.GetTypedColumnValue<Guid>("CreatedById");
            if (ownerId != Guid.Empty && categoryId == new Guid("e52bd583-7825-e011-8165-00155d043204")/*Дзвінок*/) DeleteRight(recordId, ownerId);
            if (authorId != Guid.Empty && categoryId == new Guid("e52bd583-7825-e011-8165-00155d043204")/*Дзвінок*/) DeleteRight(recordId, authorId);
        }

        public void DeleteRight(Guid recordId, Guid userContactId)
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
                        EntitySchemaRecordRightOperation.Read, "Activity", recordId);
                    UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userEntity.PrimaryColumnValue,
                        EntitySchemaRecordRightOperation.Edit, "Activity", recordId);
                    UserConnection.DBSecurityEngine.ForceDeleteEntitySchemaRecordRightLevel(userEntity.PrimaryColumnValue,
                        EntitySchemaRecordRightOperation.Delete, "Activity", recordId);
                }
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("Activity_DeleteRight", ex);
            }
        }

        public void SetActivityOwnerRightLevel(Guid activityId, Guid ownerId)
        {
            try
            {
                var userEntity = BtcEntityHelperBase.GetEntities("SysAdminUnit",
                new Dictionary<string, object>
                {
                    {"Contact", ownerId}
                }, new List<string> { "Id" }, UserConnection, false, false).FirstOrDefault();
                if (userEntity != null && userEntity.PrimaryColumnValue != new Guid("7f3b869f-34f3-4f20-ab4d-7480a5fdf647"))
                {
                    UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(userEntity.PrimaryColumnValue, "Activity",
                        activityId, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Allow);
                    UserConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(userEntity.PrimaryColumnValue, "Activity",
                        activityId, EntitySchemaRecordRightOperation.Edit, EntitySchemaRecordRightLevel.Allow);
                }
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error("Activity_SetActivityOwnerRightLevel", ex);
            }
        }
    }
}
