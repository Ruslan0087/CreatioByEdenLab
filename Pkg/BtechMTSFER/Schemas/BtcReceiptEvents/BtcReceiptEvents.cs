using Btech.Base.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terrasoft.Configuration;
using Terrasoft.Configuration.ESN;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core.Factories;
using Terrasoft.Core.Process.Configuration;

[EntityEventListener(SchemaName = "BtcReceipt")]
public class BtcReceiptEvents : BaseEntityEventListener
{
    public override void OnUpdated(object sender, EntityAfterEventArgs e)
    {
        var entity = (Entity)sender;
        
        if (e.ModifiedColumnValues.Any(x => x.Name == "BtcReceiptStatusId"))
        {
            var statusName = entity.GetColumnDisplayValue(entity.Schema.Columns.GetByName("BtcReceiptStatus"));
            var oldStatusId = (Guid?)e.ModifiedColumnValues.GetByName("BtcReceiptStatusId").OldValue;
            var statusEnt = BtcEntityHelperBase.GetEntity(
                "BtcReceiptStatus",
                oldStatusId ?? Guid.Empty,
                new List<string> { "Id", "Name" },
                entity.UserConnection, false, false);
            var message = $"Статус змінено з: {statusEnt?.GetTypedColumnValue<string>("Name")}, на: {statusName}";
            SetToESNAboutChangeColumn(entity, message);
        }

        if (e.ModifiedColumnValues.Any(x => x.Name == "BtcAmount") &&
            entity.GetTypedColumnValue<Guid>("BtcOperationTypeId") == new Guid("ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1"))//Службова операція
        {
            var newAmount = entity.GetTypedColumnValue<double>("BtcAmount");
            var oldAmount = (decimal)e.ModifiedColumnValues.GetByName("BtcAmount").OldValue;
            var message = $"Суму змінено з: {oldAmount}, на: {newAmount}";
            SetToESNAboutChangeColumn(entity, message);
            
            var mainOperationEnt = BtcEntityHelperBase.GetEntity("BtcReceipt", entity.GetTypedColumnValue<Guid>("BtcMainReceiptId"), entity.UserConnection);
            if (mainOperationEnt != null)
            {
                message = $"Суму в службовій операції N{entity.GetTypedColumnValue<string>("BtcName")} змінено з: {oldAmount}, на: {newAmount}";
                SetToESNAboutChangeColumn(mainOperationEnt, message);
            }
        }
    }

    public override void OnSaving(object sender, EntityBeforeEventArgs e)
    {
        var entity = (Entity)sender;

        CalculateValues(entity);
        SetSupplier(entity);
        SetAccount(entity);

        var changedColumnValues = entity.GetChangedColumnValues().ToList();
        if (changedColumnValues.Any(x => x.Name == "Id"))
        {
            BeforeInsert(entity);
            return;
        }

        var organizationBankAccount = entity.GetTypedColumnValue<string>("BtcOrganizationBankAccount");
        var organizationId = entity.GetTypedColumnValue<Guid>("BtcSupplierId");
        if (!string.IsNullOrEmpty(organizationBankAccount) && organizationId != Guid.Empty)
        {
            var supplierBillingInfoEntity = BtcEntityHelperBase.GetEntity("AccountBillingInfo",
                new Dictionary<string, object>
                {
                    {"Account", organizationId},
                    {"BtcAccountNumber", organizationBankAccount}
                }, entity.UserConnection);
            if (supplierBillingInfoEntity == null)
            {
                supplierBillingInfoEntity = BtcEntityHelperBase.CreateEntity("AccountBillingInfo", entity.UserConnection);
                supplierBillingInfoEntity.SetColumnValue("AccountId", organizationId);
                supplierBillingInfoEntity.SetColumnValue("BtcAccountNumber", organizationBankAccount);
                supplierBillingInfoEntity.SetColumnValue("Name", organizationBankAccount);
                supplierBillingInfoEntity.Save(false);
            }
            entity.SetColumnValue("BtcSupplierBillingInfoId", supplierBillingInfoEntity.PrimaryColumnValue);
        }
        else
        {
            entity.SetColumnValue("BtcSupplierBillingInfoId", null);
        }

        var accountBankAccount = entity.GetTypedColumnValue<string>("BtcCorrespondentAccount");
        var accountId = entity.GetTypedColumnValue<Guid>("BtcAccountId");
        if (!string.IsNullOrEmpty(accountBankAccount) && accountId != Guid.Empty)
        {
            var accountBillingInfoEntity = BtcEntityHelperBase.GetEntity("AccountBillingInfo",
                new Dictionary<string, object>
                {
                    {"Account", accountId},
                    {"BtcAccountNumber", accountBankAccount}
                }, entity.UserConnection);
            if (accountBillingInfoEntity == null)
            {
                accountBillingInfoEntity = BtcEntityHelperBase.CreateEntity("AccountBillingInfo", entity.UserConnection);
                var createBankFromReceipt = Btech.BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcCreateBankFromReceipt", entity.UserConnection);
                if (createBankFromReceipt)
                {
                    var correspondentMFO = entity.GetTypedColumnValue<string>("BtcCorrespondentMFOBank");
                    if (!string.IsNullOrWhiteSpace(correspondentMFO))
                    {
                        var bank = BtcEntityHelperBase.GetEntity("BtcBank",
                            new Dictionary<string, object>
                            {
                                {"BtcCode", new RightFilterOperand{ ComparisonType = FilterComparisonType.Contain, Value = correspondentMFO} }
                            }, entity.UserConnection);
                        if (bank == null)
                        {
                            bank = BtcEntityHelperBase.CreateEntity("BtcBank", entity.UserConnection);
                            bank.SetColumnValue("Name", "Без назви.");
                        }
                        bank.SetColumnValue("BtcCode", correspondentMFO);
                        bank.Save(false);
                        accountBillingInfoEntity.SetColumnValue("BtcBankLookupId", bank.PrimaryColumnValue);
                        accountBillingInfoEntity.SetColumnValue("BtcBank", bank.GetTypedColumnValue<string>("Name"));
                        accountBillingInfoEntity.SetColumnValue("BtcMFO", correspondentMFO);
                    }
                }

                accountBillingInfoEntity.SetColumnValue("AccountId", accountId);
                accountBillingInfoEntity.SetColumnValue("BtcAccountNumber", accountBankAccount);
                accountBillingInfoEntity.SetColumnValue("Name", accountBankAccount);
                accountBillingInfoEntity.Save(false);
            }
            entity.SetColumnValue("BtcAccountBillingInfoId", accountBillingInfoEntity.PrimaryColumnValue);
        }
        else
        {
            entity.SetColumnValue("BtcAccountBillingInfoId", null);
        }
    }

    public override void OnDeleted(object sender, EntityAfterEventArgs e)
    {
        var entity = (Entity)sender;

        var serviceOperation = new Guid("ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1");//Службова операція
        var operationTypeId = entity.GetTypedColumnValue<Guid>("BtcOperationTypeId");
        var mainReceiptId = entity.GetTypedColumnValue<Guid>("BtcMainReceiptId");
        if (operationTypeId == serviceOperation && mainReceiptId != Guid.Empty)
        {
            var mainOperationEnt = BtcEntityHelperBase.GetEntity(
                "BtcReceipt", mainReceiptId, entity.UserConnection);
            var number = entity.GetTypedColumnValue<string>("BtcName");
            var message = $"Службову операцію N{number} видалено.";
            SetToESNAboutChangeColumn(mainOperationEnt, message);
        }
    }

    private void BeforeInsert(Entity entity)
    {
        var userTask = new GenerateSequenseNumberUserTask(entity.UserConnection);
        var name = userTask.GenerateSequenseNumber(entity.Schema, entity.UserConnection);
        entity.SetColumnValue("BtcName", name);

        var operationType = entity.GetTypedColumnValue<Guid>("BtcOperationTypeId");
        if (operationType == Guid.Empty)
        {
            entity.SetColumnValue("BtcOperationTypeId", new Guid("240d27d2-e4fb-43ca-8418-3c729b2c1503"));
        }
        if (operationType == new Guid("ccfd3fe2-a7e7-429d-b16e-fd6cc5ceaed1"))//Службові
        {
            if (!entity.GetTypedColumnValue<string>("BtcName").Contains("S-"))
            {
                entity.SetColumnValue("BtcName", "S-" + entity.GetTypedColumnValue<string>("BtcName"));
            }
        }
        else if (operationType == new Guid("240d27d2-e4fb-43ca-8418-3c729b2c1503") && //Головна
                 entity.GetTypedColumnValue<string>("BtcName").Contains("S-"))
        {
            entity.SetColumnValue("BtcName", entity.GetTypedColumnValue<string>("BtcName").Replace("S-", ""));
        }

        var operationDate = entity.GetTypedColumnValue<DateTime>("BtcOperationDate");
        var edrpou = entity.GetTypedColumnValue<string>("BtcCorrespondentEdrpou");
        var amount = entity.GetTypedColumnValue<double>("BtcAmount");

        var dublicateReceipts = BtcEntityHelperBase.GetEntities("BtcReceipt",
            new Dictionary<string, object>
            {
                {"BtcOperationDate", operationDate},
                {"BtcCorrespondentEdrpou", edrpou},
                {"BtcAmount", amount}
            }, entity.UserConnection);
        var isManualRecord = entity.GetTypedColumnValue<bool>("BtcIsManualRecord");
        if (dublicateReceipts.Count > 0 && !isManualRecord)
        {
            var title = $"Операція №{entity.GetTypedColumnValue<string>("BtcName")}, імпортована {DateTime.Now} (Дата операції - {operationDate.ToString("d", CultureInfo.GetCultureInfo("de-DE"))}, ЄДРПОУ кореспондента - {edrpou}, Сума - {amount}), є дублем операції №{dublicateReceipts.First().GetTypedColumnValue<string>("BtcName")}(операція, яка вже існує в системі) та видалена з системи.";
            Btech.Base.Reminding.BtcRemindingHelperBase.CreateReminding(
                title, title, dublicateReceipts.First.Value,
                new List<Guid> { entity.UserConnection.CurrentUser.ContactId },
                entity.UserConnection);

            entity.SetColumnValue("BtcIsDuplicate", true);
        }
        else if (dublicateReceipts.Count > 0 && isManualRecord)
        {
            var title = $"Операція №{entity.GetTypedColumnValue<string>("BtcName")}, імпортована {DateTime.Now} (Дата операції - {operationDate.ToString("d", CultureInfo.GetCultureInfo("de-DE"))}, ЄДРПОУ кореспондента - {edrpou}, Сума - {amount}), є дублем операції №{dublicateReceipts.First().GetTypedColumnValue<string>("BtcName")}(операція, яка вже існує в системі) та видалена з системи.";

            PopupNotification(title, entity.UserConnection.CurrentUser.Id);
            entity.SetColumnValue("BtcIsDuplicate", true);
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

    private void CalculateValues(Entity entity)
    {
        if (entity.GetTypedColumnValue<Guid>("BtcOperationTypeId") != new Guid("240d27d2-e4fb-43ca-8418-3c729b2c1503"))//Головна
        {
            var mainReceiptId = entity.GetTypedColumnValue<Guid>("BtcMainReceiptId");
            if (mainReceiptId != Guid.Empty)
            {
                var mainReceiptEntity = BtcEntityHelperBase.GetEntity("BtcReceipt", mainReceiptId, entity.UserConnection);

                var summServiceReceiptsSarrival = BtcEntityHelperBase.GetEntities("BtcReceipt", new Dictionary<string, object>
                    {
                        {"BtcMainReceipt", mainReceiptId},
                        {"BtcBuyerSupplierDocument",new Guid("ced06698-f192-4fda-b288-4550b2e9f386")}//Прихід
					}, entity.UserConnection)
                    .Where(x => x.PrimaryColumnValue != entity.PrimaryColumnValue)
                    .Sum(x => x.GetTypedColumnValue<double>("BtcAmount"));

                var summServiceReceiptsReturn = BtcEntityHelperBase.GetEntities("BtcReceipt", new Dictionary<string, object>
                    {
                        {"BtcMainReceipt",mainReceiptId},
                        {"BtcBuyerSupplierDocument",new Guid("ab78cd43-6899-4342-9b90-ac46f797a1d3")}//Повернення
					}, entity.UserConnection)
                    .Where(x => x.PrimaryColumnValue != entity.PrimaryColumnValue)
                    .Sum(x => x.GetTypedColumnValue<double>("BtcAmount"));

                var typeId = entity.GetTypedColumnValue<Guid>("BtcBuyerSupplierDocumentId");

                if (typeId == new Guid("ced06698-f192-4fda-b288-4550b2e9f386"))/*Прихід*/
                {
                    summServiceReceiptsSarrival += entity.GetTypedColumnValue<double>("BtcAmount");
                }
                else if (typeId == new Guid("ab78cd43-6899-4342-9b90-ac46f797a1d3"))/*Повернення*/
                {
                    summServiceReceiptsReturn += entity.GetTypedColumnValue<double>("BtcAmount");
                }

                var btcRaspredelenie = mainReceiptEntity.GetTypedColumnValue<double>("BtcAmount") - summServiceReceiptsSarrival;

                mainReceiptEntity.SetColumnValue("BtcRozpodileno", summServiceReceiptsSarrival);
                mainReceiptEntity.SetColumnValue("BtcRaspredelenie", btcRaspredelenie);
                mainReceiptEntity.SetColumnValue("BtcPovernennya", summServiceReceiptsReturn);
                if (summServiceReceiptsSarrival >= mainReceiptEntity.GetTypedColumnValue<double>("BtcAmount"))
                {
                    mainReceiptEntity.SetColumnValue("BtcReceiptStatusId", new Guid("8fd0da83-36f7-4e8c-b7d1-ddd613c635f0"));//Розподілена
                }
                mainReceiptEntity.Save(false);
            }
        }
    }

    private void SetSupplier(Entity entity)
    {
        if (entity.GetTypedColumnValue<Guid>("BtcSupplierId") == Guid.Empty)
        {
            var suppEDRPOU = entity.GetTypedColumnValue<string>("BtcOrganizationEdrpou");

            if (!string.IsNullOrWhiteSpace(suppEDRPOU))
            {
                var organization = BtcEntityHelperBase.GetEntities("Account", new Dictionary<string, object>
                    {
                        {"BtcEDRPOU1", suppEDRPOU}
                    }, entity.UserConnection).FirstOrDefault();
                if (organization != null)
                {
                    var organizationId = organization.PrimaryColumnValue;
                    entity.SetColumnValue("BtcSupplierId", organizationId);
                }
            }
        }
    }

    private void SetAccount(Entity entity)
    {
        if (entity.GetTypedColumnValue<Guid>("BtcAccountId") == Guid.Empty)
        {
            var corresEDRPOU = entity.GetTypedColumnValue<string>("BtcCorrespondentEdrpou");
            if (!string.IsNullOrWhiteSpace(corresEDRPOU))
            {
                var correspondent = BtcEntityHelperBase.GetEntities("Account", new Dictionary<string, object>
                    {
                        {"BtcEDRPOU1", corresEDRPOU}
                    }, entity.UserConnection).FirstOrDefault();
                var correspondentId = correspondent?.PrimaryColumnValue ?? Guid.Empty;
                if (correspondentId != Guid.Empty)
                {
                    entity.SetColumnValue("BtcAccountId", correspondentId);
                }
                else
                {
                    var correspondentContact = BtcEntityHelperBase.GetEntities("Contact", new Dictionary<string, object>
                        {
                            {"BtcIPN", corresEDRPOU}
                        }, entity.UserConnection).FirstOrDefault();
                    if (correspondentContact != null)
                    {
                        var correspondentContactId = correspondentContact.PrimaryColumnValue;
                        entity.SetColumnValue("BtcContactId", correspondentContactId);
                    }
                }

            }
        }
    }

    private void PopupNotification(string textMessage, Guid sysUserId)
    {
        var messageJson = JsonConvert.SerializeObject(new { message = textMessage, userId = sysUserId });
        MsgChannelUtilities.PostMessageToAll("BtcUniversalNotifications", messageJson);
    }
}
