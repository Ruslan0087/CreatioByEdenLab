using Btech.Base.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Configuration.ESN;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core.Factories;

namespace Terrasoft.Configuration
{
    [EntityEventListener(SchemaName = "BtcLicenses")]
    public class BtcLicensesEvents : BaseEntityEventListener
    {
        public override void OnInserting(object sender, EntityBeforeEventArgs e)
        {
            var entity = (Entity)sender;
            SetExperience(entity);
        }

        public override void OnSaving(object sender, EntityBeforeEventArgs e)
        {
            var entity = (Entity)sender;

            var changedColumnValues = entity.GetChangedColumnValues().ToList();
            var productId = entity.GetTypedColumnValue<Guid>("BtcUcdProductId");
            if (productId != Guid.Empty && changedColumnValues.Any(x => x.Name == "BtcUcdProductId"))
            {
                var productEntity = BtcEntityHelperBase.GetEntity("Product", productId, entity.UserConnection);
                if (productEntity != null)
                {
                    var productCode = productEntity.GetTypedColumnValue<string>("Code");
                    entity.SetColumnValue("BtcUcdProductCode", productCode);
                }
            }
            BtcSetInterval(entity);
            if (changedColumnValues.Exists(x => x.Name == "BtcFinshDate"))
            {
                var newFinshDate = entity.GetTypedColumnValue<DateTime>("BtcFinshDate");
                var finishDate = new DateTime(newFinshDate.Year, newFinshDate.Month, newFinshDate.Day, 23, 59, 0);
                entity.SetColumnValue("BtcFinshDate", finishDate);
            }
            if (changedColumnValues.Exists(x => x.Name == "Id"))
            {
                return;
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcUcdProductId" || x.Name == "BtcUcdContactId" || x.Name == "BtcUcdTypeId"))
            {
                SetExperience(entity);
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcUcdContactId"))
            {
                var ucdContactId = entity.GetTypedColumnValue<Guid>("BtcUcdContactId");
                if (ucdContactId != default)
                {
                    var ucdContactEnt = BtcEntityHelperBase.GetEntity("Contact", ucdContactId, entity.UserConnection);
                    if (ucdContactEnt != null)
                    {
                        var contactPIN = ucdContactEnt.GetTypedColumnValue<string>("BtcPINCode");
                        var contactEmail = ucdContactEnt.GetTypedColumnValue<string>("Email");
                        if (!string.IsNullOrWhiteSpace(contactPIN))
                        {
                            entity.SetColumnValue("BtcUcdContactPIN", contactPIN);
                        }
                        if (!string.IsNullOrWhiteSpace(contactEmail))
                        {
                            entity.SetColumnValue("BtcUcdEmail", contactEmail);
                        }
                    }
                }
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcUcdStartDate"))
            {
                var newStartDate = entity.GetTypedColumnValue<DateTime>("BtcUcdStartDate");
                var oldStartDate = entity.GetTypedOldColumnValue<DateTime>("BtcUcdStartDate");
                var message = $"Дата старту змінена з: {oldStartDate:dd.MM.yyyy}, на: {newStartDate:dd.MM.yyyy}";
                SetToESNAboutChangeColumn(entity, message);
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcFinshDate"))
            {
                var newFinshDate = entity.GetTypedColumnValue<DateTime>("BtcFinshDate");
                var oldFinshDate = entity.GetTypedOldColumnValue<DateTime>("BtcFinshDate");
                var message = $"Дата закінчення змінена з: {oldFinshDate:dd.MM.yyyy}, на: {newFinshDate:dd.MM.yyyy}";
                SetToESNAboutChangeColumn(entity, message);
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcUcdManager2Id"))
            {
                var newUcdManager2 = entity.GetTypedColumnValue<Guid>("BtcUcdManager2Id");
                var oldUcdManager2 = entity.GetTypedOldColumnValue<Guid>("BtcUcdManager2Id");
                if (newUcdManager2 != Guid.Empty && oldUcdManager2 != Guid.Empty)
                {
                    var newUcdManager2Ent = BtcEntityHelperBase.GetEntity("Contact", newUcdManager2, entity.UserConnection);
                    var oldUcdManager2Ent = BtcEntityHelperBase.GetEntity("Contact", oldUcdManager2, entity.UserConnection);
                    var message = $"Менеджера супроводу змінено з: {oldUcdManager2Ent.GetTypedColumnValue<string>("Name")}, на: {newUcdManager2Ent.GetTypedColumnValue<string>("Name")}";
                    SetToESNAboutChangeColumn(entity, message);
                }
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcUcdManager1Id"))
            {
                var newUcdManager1 = entity.GetTypedColumnValue<Guid>("BtcUcdManager1Id");
                var oldUcdManager1 = entity.GetTypedOldColumnValue<Guid>("BtcUcdManager1Id");
                if (newUcdManager1 != Guid.Empty && oldUcdManager1 != Guid.Empty)
                {
                    var newUcdManager1Ent = BtcEntityHelperBase.GetEntity("Contact", newUcdManager1, entity.UserConnection);
                    var oldUcdManager1Ent = BtcEntityHelperBase.GetEntity("Contact", oldUcdManager1, entity.UserConnection);
                    var message = $"Відповідального змінено з: {oldUcdManager1Ent.GetTypedColumnValue<string>("Name")}, на: {newUcdManager1Ent.GetTypedColumnValue<string>("Name")}";
                    SetToESNAboutChangeColumn(entity, message);
                }
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcPeriod"))
            {
                var newPeriod = entity.GetTypedColumnValue<int>("BtcPeriod");
                var oldPeriod = entity.GetTypedOldColumnValue<int>("BtcPeriod");
                var message = $"Період змінено з: {oldPeriod}, на: {newPeriod}";
                SetToESNAboutChangeColumn(entity, message);
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcPeriodPlus"))
            {
                var newPeriodPlus = entity.GetTypedColumnValue<int>("BtcPeriodPlus");
                var oldPeriodPlus = entity.GetTypedOldColumnValue<int>("BtcPeriodPlus");
                var message = $"Період плюс змінено з: {oldPeriodPlus}, на: {newPeriodPlus}";
                SetToESNAboutChangeColumn(entity, message);
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcInterval"))
            {
                var newBtcInterval = entity.GetTypedColumnValue<int>("BtcInterval");
                var oldBtcInterval = entity.GetTypedOldColumnValue<int>("BtcInterval");
                var message = $"Інтервал змінено з: {oldBtcInterval}, на: {newBtcInterval}";
                SetToESNAboutChangeColumn(entity, message);
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcUKDStageId"))
            {
                var newUKDStage = entity.GetTypedColumnValue<Guid>("BtcUKDStageId");
                var oldUKDStage = entity.GetTypedOldColumnValue<Guid>("BtcUKDStageId");
                if (newUKDStage != Guid.Empty && oldUKDStage != Guid.Empty)
                {
                    var newUKDStageEnt = BtcEntityHelperBase.GetEntity("BtcUKDStageLook", newUKDStage, entity.UserConnection);
                    var oldUKDStageEnt = BtcEntityHelperBase.GetEntity("BtcUKDStageLook", oldUKDStage, entity.UserConnection);
                    var message = $"Стан змінено з: {oldUKDStageEnt.GetTypedColumnValue<string>("Name")}, на: {newUKDStageEnt.GetTypedColumnValue<string>("Name")}";
                    SetToESNAboutChangeColumn(entity, message);
                }
            }
            if (entity.GetTypedColumnValue<DateTime>("BtcFinshDate") == default &&
                entity.GetTypedColumnValue<DateTime>("BtcUcdStartDate") != default &&
                entity.GetTypedColumnValue<int>("BtcPeriod") != 0)
            {
                var period = entity.GetTypedColumnValue<int>("BtcPeriod");
                entity.SetColumnValue("BtcFinshDate", entity.GetTypedColumnValue<DateTime>("BtcUcdStartDate").AddMonths(period));
            }
            if (changedColumnValues.Exists(x => x.Name == "BtcLookup1Id") && !changedColumnValues.Any(x => x.Name == "Id"))//Зміна поля "Активував УКД"
            {
                var activateContactId = entity.GetTypedColumnValue<Guid>("BtcLookup1Id");
                if (activateContactId != default)
                {
                    var contact = BtcEntityHelperBase.GetEntity("Contact", activateContactId, entity.UserConnection);
                    var contactCommunicationEntity = BtcEntityHelperBase.GetEntity("ContactCommunication",
                        new Dictionary<string, object>()
                        {
                            {"CommunicationType", new Guid("3f2d0f43-eab9-4025-8a87-6936abe598fd")},//Email основний
            		        {"Contact", contact.PrimaryColumnValue}
                        }, entity.UserConnection);

                    var emailActive = "";

                    if (contactCommunicationEntity != null)
                    {
                        emailActive = contactCommunicationEntity.PrimaryDisplayColumnValue;
                    }
                    else
                    {
                        emailActive = contact.GetTypedColumnValue<string>("Email");
                    }

                    entity.SetColumnValue("BtcEmailActive", emailActive);
                    entity.SetColumnValue("BtcPINactive", contact.GetTypedColumnValue<string>("BtcPINCode"));
                    entity.SetColumnValue("BtcBitrixIDActive", contact.GetTypedColumnValue<string>("BtcBitrixId"));
                }
                else
                {
                    entity.SetColumnValue("BtcEmailActive", "");
                    entity.SetColumnValue("BtcPINactive", "");
                    entity.SetColumnValue("BtcBitrixIDActive", "");
                }
            }
        }

        public override void OnDeleting(object sender, EntityBeforeEventArgs e)
        {
            var entity = (Entity)sender;

            PopupNotification("Видаляти УКД заборонено!", entity.UserConnection.CurrentUser.Id);
            throw new Exception("Видаляти УКД заборонено!");
        }

        private void PopupNotification(string textMessage, Guid sysUserId)
        {
            var messageJson = JsonConvert.SerializeObject(new { message = textMessage, userId = sysUserId });
            MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson);
        }

        private void SetExperience(Entity entity)
        {
            var contactId = entity.GetTypedColumnValue<Guid>("BtcUcdContactId");
            var licenseTypeId = entity.GetTypedColumnValue<Guid>("BtcUcdTypeId");
            var productId = entity.GetTypedColumnValue<Guid>("BtcUcdProductId");
            if (contactId != Guid.Empty && productId != Guid.Empty && licenseTypeId == new Guid("b8794283-ea41-4386-aa78-aff0f94c7ffa"))//Класичний
            {
                var productEntity = BtcEntityHelperBase.GetEntity("Product", productId, entity.UserConnection);
                if (productEntity != null)
                {
                    var mainProductId = productEntity.GetTypedColumnValue<Guid>("BtcMainProduct2Id");
                    var createdOn = entity.GetTypedColumnValue<DateTime>("CreatedOn");

                    var checkCount = BtcEntityHelperBase.GetEntities("BtcLicenses",
                        new Dictionary<string, object>
                        {
                            {"BtcUcdContact", contactId},
                            {"BtcUcdType", new Guid("b8794283-ea41-4386-aa78-aff0f94c7ffa")},//Класичний
            			    {"BtcUcdProduct.BtcMainProduct2", mainProductId},
                            {"CreatedOn", new RightFilterOperand { ComparisonType = FilterComparisonType.Less, Value = createdOn}}
                        }, entity.UserConnection).Where(x => x.GetTypedColumnValue<Guid>("Id") != entity.GetTypedColumnValue<Guid>("Id"));

                    if (checkCount.Count() < 1)
                    {
                        entity.SetColumnValue("BtcExperienceId", new Guid("5bf62a6d-4fd1-4626-9e84-5ee43201aaa6"));//Молодий
                    }
                    else
                    {
                        var lastEntity = checkCount.OrderBy(x => x.GetTypedColumnValue<DateTime>("BtcFinshDate")).Last();
                        var startDate = entity.GetTypedColumnValue<DateTime>("BtcUcdStartDate");
                        var res = startDate - lastEntity.GetTypedColumnValue<DateTime>("BtcFinshDate");

                        var days = res.TotalDays;
                        if (days > 180)
                        {
                            entity.SetColumnValue("BtcExperienceId", new Guid("5bf62a6d-4fd1-4626-9e84-5ee43201aaa6"));//Молодий
                        }
                        else if (days <= 180)
                        {
                            entity.SetColumnValue("BtcExperienceId", new Guid("547f25f7-eadd-414b-ad9b-239ccecda5fb"));//Досвідчений
                        }
                    }
                }
                else
                {
                    entity.SetColumnValue("BtcExperienceId", null);//Очищення
                }
            }
            else
            {
                entity.SetColumnValue("BtcExperienceId", null);//Очищення
            }
        }

        private void SetToESNAboutChangeColumn(Entity currentEntity, string message)
        {
            var centerFactory = ClassFactory.Get<IEsnCenterFactory>();
            var esnCenter = centerFactory.CreateEsnCenter(currentEntity.UserConnection);

            var esnMessage = new EsnWriteMessageDTO
            {
                SchemaUId = currentEntity.Schema.UId,
                EntityId = currentEntity.PrimaryColumnValue,
                Message = message
            };
            esnCenter.PostMessage(esnMessage);
        }

        private void BtcSetInterval(Entity entity)
        {
            var period = entity.GetTypedColumnValue<int>("BtcPeriod");
            var periodPlus = entity.GetTypedColumnValue<int>("BtcPeriodPlus");
            entity.SetColumnValue("BtcInterval", period + periodPlus);
        }
    }
}
