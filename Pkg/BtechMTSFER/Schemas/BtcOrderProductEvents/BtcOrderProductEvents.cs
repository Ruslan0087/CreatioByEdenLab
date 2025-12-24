using Btech.Base.Entities;
using Common.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Configuration;
using Terrasoft.Configuration.ESN;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core.Factories;

[EntityEventListener(SchemaName = "OrderProduct")]
public class BtcOrderProductEvents : BaseEntityEventListener
{
    private bool _needRecalculateContractFields;
    private Guid _contractId = Guid.Empty;

    public override void OnDeleted(object sender, EntityAfterEventArgs e)
    {
        var entity = (Entity)sender;

        RecalculateFieldsInContract(entity.UserConnection);
        RecalculateOrderFields(entity, true);

        var lotId = entity.GetTypedColumnValue<Guid>("BtcLotId");
        if (lotId != Guid.Empty)
        {
            var lotEntity = BtcEntityHelperBase.GetEntity("BtcLot", lotId, entity.UserConnection);
            if (lotEntity != null && lotEntity.GetTypedColumnValue<bool>("BtcSet"))
            {
                var orderProductEntities = BtcEntityHelperBase.GetEntities("OrderProduct",
                    new Dictionary<string, object>
                    {
                        { "Order", entity.GetTypedColumnValue<Guid>("OrderId") },
                        { "BtcLot", lotId },
                        { "Id" , new RightFilterOperand { ComparisonType = FilterComparisonType.NotEqual, Value = entity.PrimaryColumnValue } }
                    }, entity.UserConnection);
                for (var i = 0; i < orderProductEntities.Count; i++)
                {
                    orderProductEntities[i].Delete();
                }
                var messageJson = JsonConvert.SerializeObject(new { userId = entity.UserConnection.CurrentUser.Id });

                MsgChannelUtilities.PostMessageToAll("BtcMTSFEROrderReload", messageJson);
            }
        }
    }

    public override void OnSaving(object sender, EntityBeforeEventArgs e)
    {
        var entity = (Entity)sender;

        BtcSaving(entity);
    }

    public override void OnSaved(object sender, EntityAfterEventArgs e)
    {
        base.OnSaved(sender, e);
        var entity = (Entity)sender;

        RecalculateFieldsInProduct(entity);
        var addedFromSelection = entity.GetTypedColumnValue<bool>("BtcAddedFromProductSelection");
        if (!addedFromSelection || e.ModifiedColumnValues.Any(x => x.Name == "Amount"))
        {
            RecalculateOrderFields(entity);
        }
        BtcSaved(entity);
    }

    private void RecalculateFieldsInContract(UserConnection userConnection)
    {
        if (_contractId != Guid.Empty)
        {
            var contractEntity = BtcEntityHelperBase.GetEntity("Contract", _contractId, userConnection);
            if (contractEntity != null)
            {
                var allOrderProduct = BtcEntityHelperBase.GetEntities("OrderProduct",
                    new Dictionary<string, object>
                    {
                        { "Contract", _contractId }
                    }, userConnection);

                var amount = allOrderProduct.Sum(x => x.GetTypedColumnValue<double>("Amount"));
                var amountVat = allOrderProduct.Sum(x => x.GetTypedColumnValue<double>("TaxAmount"));
                contractEntity.SetColumnValue("BtcPayment1", amount * 0.4);
                contractEntity.SetColumnValue("BtcPayment2", amount * 0.4);
                contractEntity.SetColumnValue("BtcPayment3", amount * 0.2);
                contractEntity.SetColumnValue("BtcPDVSumm", amountVat);
                contractEntity.SetColumnValue("BtcSumm", amount);
                contractEntity.SetColumnValue("BtcSummWithoutPDV", amount - amountVat);
                contractEntity.Save(false);
            }
        }
    }

    private void RecalculateOrderFields(Entity entity, bool delete = false)
    {
        var orderId = entity.GetTypedColumnValue<Guid>("OrderId");
        if (orderId != Guid.Empty)
        {
            var allOrderProduct = BtcEntityHelperBase.GetEntities("OrderProduct",
            new Dictionary<string, object>
            {
                { "Order", orderId }
            }, entity.UserConnection);

            double sum = 0;
            double taxSumm = 0;
            double summWithoutVAT = 0;
            var count = 1;

            foreach (var product in allOrderProduct)
            {
                if (delete)
                {
                    if (product.PrimaryColumnValue != entity.PrimaryColumnValue)
                    {
                        sum += product.GetTypedColumnValue<double>("Amount");
                        taxSumm += product.GetTypedColumnValue<double>("TaxAmount");
                        summWithoutVAT += product.GetTypedColumnValue<double>("BtcPriceWithoutVAT");
                    }
                    product.SetColumnValue("BtcNumber", count);
                    product.Save(false);
                    count++;
                }
                else
                {
                    sum += product.GetTypedColumnValue<double>("Amount");
                    taxSumm += product.GetTypedColumnValue<double>("TaxAmount");
                    summWithoutVAT += product.GetTypedColumnValue<double>("BtcPriceWithoutVAT");
                }
            }

            var orderEntity = BtcEntityHelperBase.GetEntity("Order", orderId, entity.UserConnection);
            orderEntity.SetColumnValue("Amount", sum);
            orderEntity.SetColumnValue("BtcVATSum", taxSumm);
            orderEntity.SetColumnValue("BtcSummWithoutVAT", summWithoutVAT);
            orderEntity.Save(false);
        }
    }

    private void BtcSaving(Entity entity)
    {
        var changedColumnValues = entity.GetChangedColumnValues().ToList();
        if (changedColumnValues.Exists(x => x.Name == "BtcContactId"))
        {
            LogManager.GetLogger("OrderProduct_BtechMTSFEREventsProcess").Info("OrderProduct_BtcSaving_SendContactPersonRes BtcContactId Changed");
            var contactPersonId = entity.GetTypedColumnValue<Guid>("BtcContactId");
            var currentOrderId = entity.GetTypedColumnValue<Guid>("OrderId");
            if (contactPersonId != Guid.Empty && currentOrderId != Guid.Empty)
            {
                var contactEntity = BtcEntityHelperBase.GetEntity("Contact", contactPersonId, new List<string> { "Id", "BtcContactPersonGuid1C", "BtcPINCode" }, entity.UserConnection, false, false);
                var orderEntity = BtcEntityHelperBase.GetEntity("Order", currentOrderId, new List<string> { "Id", "BtcGuid1C" }, entity.UserConnection, false, false);
                if (contactEntity != null && orderEntity != null && !string.IsNullOrWhiteSpace(orderEntity.GetTypedColumnValue<string>("BtcGuid1C")))
                {
                    var send1CHelper = new BtcSendOrderTo1CHelper(entity.UserConnection);
                    var pinPerson = contactEntity.GetTypedColumnValue<string>("BtcPINCode");
                    var sendContractRes = send1CHelper.SendTo1CByMapping(contactEntity.PrimaryColumnValue, "BtcContactPersonMappingId", pinPerson);
                    if (sendContractRes.Item1)
                    {
                        sendContractRes = send1CHelper.GetFrom1CByMapping(pinPerson, "BtcContactPersonMappingId", true);
                        LogManager.GetLogger("OrderProduct_BtechMTSFEREventsProcess").Info($"OrderProduct_BtcSaving_SendContactPersonRes sendContractRes = {sendContractRes.Item1} text = {sendContractRes.Item2}");
                    }
                }
            }
        }
        ChangeContractFor1C(entity.GetTypedColumnValue<Guid>("ContractId"), entity.UserConnection);
        if (changedColumnValues.Exists(x => x.Name == "ContractId"))
        {
            _needRecalculateContractFields = true;
            var currentContractId = entity.GetTypedColumnValue<Guid>("ContractId");
            var oldContractId = entity.GetTypedOldColumnValue<Guid>("ContractId");
            _contractId = currentContractId == Guid.Empty ? oldContractId : currentContractId;
        }
        if (changedColumnValues.Exists(x => x.Name == "BtcLotId") &&
            entity.GetTypedColumnValue<Guid>("BtcLotId") != Guid.Empty)
        {
            var lotEntity = BtcEntityHelperBase.GetEntity(
                "BtcLot",
                entity.GetTypedColumnValue<Guid>("BtcLotId"),
                new List<string> { "BtcLotType.Name" },
                entity.UserConnection);
            if (lotEntity != null)
            {
                entity.SetColumnValue("BtcLotName", lotEntity.PrimaryDisplayColumnValue);
                entity.SetColumnValue("BtcLotTypeName", lotEntity.GetTypedColumnValue<string>("BtcLotType_Name"));
                entity.SetColumnValue("BtcLotFinishDateSales", lotEntity.GetTypedColumnValue<DateTime>("BtcLotFinishDateSales"));
                entity.SetColumnValue("BtcLotStartDateSales", lotEntity.GetTypedColumnValue<DateTime>("BtcLotStartDateSales"));
            }
        }
        if (changedColumnValues.Exists(x => x.Name == "BtcDateStart" || x.Name == "BtcDateFinish"))
        {
            var dateStart = entity.GetTypedColumnValue<DateTime>("BtcDateStart");
            var dateFinish = entity.GetTypedColumnValue<DateTime>("BtcDateFinish");
            var ukdId = entity.GetTypedColumnValue<Guid>("BtcUKDWithLinkId");
            if (ukdId != Guid.Empty)
            {
                var ukdEntity = BtcEntityHelperBase.GetEntity("BtcLicenses", ukdId, entity.UserConnection);
                if (ukdEntity != null)
                {
                    ukdEntity.SetColumnValue("BtcFinshDate", dateFinish);
                    ukdEntity.SetColumnValue("BtcUcdStartDate", dateStart);
                    ukdEntity.Save(false);
                }
            }
        }
        if (changedColumnValues.Exists(x => x.Name == "Id"))
        {
            return;
        }

        var orderId = entity.GetTypedColumnValue<Guid>("OrderId");
        var orderEnt = BtcEntityHelperBase.GetEntity("Order", orderId, entity.UserConnection);
        var productId = entity.GetTypedColumnValue<Guid>("ProductId");
        var product = BtcEntityHelperBase.GetEntity(
            "Product", productId, new List<string> { "Name" }, entity.UserConnection, addAllSchemaColumns: false);
        var productDisplayValue = product?.GetTypedColumnValue<string>("Name");
        if (changedColumnValues.Exists(x => x.Name == "BtcDateStart") && orderEnt != null)
        {
            var newStartDate = entity.GetTypedColumnValue<DateTime>("BtcDateStart");
            var oldStartDate = entity.GetTypedOldColumnValue<DateTime>("BtcDateStart");

            var message = $"По продукту {productDisplayValue}, було змінено Дату старту з: {oldStartDate:dd.MM.yyyy}, на: {newStartDate:dd.MM.yyyy}.";
            SetToESNAboutChangeColumn(orderEnt, message);
        }
        if (changedColumnValues.Exists(x => x.Name == "BtcDateFinish"))
        {
            var newFinishDate = entity.GetTypedColumnValue<DateTime>("BtcDateFinish");
            var oldFinishDate = entity.GetTypedOldColumnValue<DateTime>("BtcDateFinish");

            var message = $"По продукту {productDisplayValue}, було змінено Дату закінчення з: {oldFinishDate:dd.MM.yyyy}, на: {newFinishDate:dd.MM.yyyy}.";
            SetToESNAboutChangeColumn(orderEnt, message);
        }
        if (changedColumnValues.Exists(x => x.Name == "Amount"))
        {
            var newAmount = entity.GetTypedColumnValue<double>("Amount");
            var oldAmount = entity.GetTypedOldColumnValue<double>("Amount");

            var message = $"По продукту {productDisplayValue}, було змінено Ціну з ПДВ з: {oldAmount}, на: {newAmount}.";
            SetToESNAboutChangeColumn(orderEnt, message);

            var vatId = entity.GetTypedColumnValue<Guid>("BtcVATId");
            var vatEntity = BtcEntityHelperBase.GetEntity("BtcVAT", vatId, entity.UserConnection);
            if (vatEntity != null)
            {
                var vatValue = vatEntity.GetTypedColumnValue<int>("BtcVATValue");
                var taxAmount = (newAmount * vatValue) / (100 + vatValue);
                entity.SetColumnValue("TaxAmount", taxAmount);
            }
        }
    }
    private static void RecalculateFieldsInProduct(Entity entity)
    {
        var amount = entity.GetTypedColumnValue<double>("Amount");
        var taxAmount = entity.GetTypedColumnValue<double>("TaxAmount");
        entity.SetColumnValue("BtcPriceWithoutVAT", amount - taxAmount);
        entity.Save(false);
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

    private void BtcSaved(Entity entity)
    {
        if (_needRecalculateContractFields)
        {
            RecalculateFieldsInContract(entity.UserConnection);
            _needRecalculateContractFields = false;
            _contractId = Guid.Empty;
        }
    }

    private void ChangeContractFor1C(Guid contractInOrderProductId, UserConnection userConnection)
    {
        if (contractInOrderProductId != Guid.Empty)
        {
            var contractEnt = BtcEntityHelperBase.GetEntity("Contract", contractInOrderProductId, userConnection);
            if (contractEnt != null)
            {
                var send1C = contractEnt.GetTypedColumnValue<bool>("BtcSend1C");
                contractEnt.SetColumnValue("BtcSend1C", !send1C);
                contractEnt.Save(false);
            }
        }
    }
}
