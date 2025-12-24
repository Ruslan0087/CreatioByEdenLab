using System.Collections.Generic;
using System;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core.Process.Configuration;
using Btech.Base.Log;
using Terrasoft.Core.Configuration;
using Terrasoft.Core;
using Btech.Base.Entities;
using System.Linq;
using Newtonsoft.Json;
using Common.Logging;

namespace Terrasoft.Configuration
{
    [EntityEventListener(SchemaName = "BtcPrescript")]
    public class BtcPrescriptEvents : BaseEntityEventListener
    {
        public override void OnInserting(object sender, EntityBeforeEventArgs e)
        {
            var entity = (Entity)sender;

            if (string.IsNullOrEmpty(entity.GetTypedColumnValue<string>("BtcName")))
            {
                SetName(entity);
            }
        }

        public override void OnSaving(object sender, EntityBeforeEventArgs e)
        {
            var entity = (Entity)sender;

            var changedColumns = entity.GetChangedColumnValues().ToList();

            var actionTypeId = entity.GetTypedColumnValue<Guid>("BtcActionTypeId");
            if (actionTypeId == new Guid("a07e0197-cdc8-4cb8-b073-3defd976ae85")/*Знижка*/ && entity.GetTypedColumnValue<int>("BtcDiscountMonthes") != 0)
            {
                entity.SetColumnValue("BtcDiscountMonthes", 0);
            }
            else if (actionTypeId == new Guid("0ea350b1-191a-4a3b-9609-f5f7b818ac9c")/*Місяці в подарунок*/ && entity.GetTypedColumnValue<int>("BtcDiscount") != 0)
            {
                entity.SetColumnValue("BtcDiscount", 0);
            }

            if (changedColumns.Exists(x => x.Name == "Id"))
            {
                return;
            }
            if (changedColumns.Exists(x => x.Name == "BtcLotValidityDate"))
            {
                var lotValidityDate = entity.GetTypedColumnValue<DateTime>("BtcLotValidityDate");
                if (lotValidityDate != default)
                {
                    var lotEntities = BtcEntityHelperBase.GetEntities("BtcLot",
                        new Dictionary<string, object>
                        {
                            {"BtcLotNakaz", entity.PrimaryColumnValue}
                        }, new List<string>(), entity.UserConnection);

                    if (lotEntities != null && lotEntities.Count > 0)
                    {
                        foreach (var lot in lotEntities)
                        {
                            lot.SetColumnValue("BtcLotTerm2", lotValidityDate);
                            lot.UseAdminRights = false;
                            lot.Save(false);
                        }
                    }
                }
            }
            if (changedColumns.Exists(x => x.Name == "BtcOrderStageId"))
            {
                var stageId = entity.GetTypedColumnValue<Guid>("BtcOrderStageId");
                var orderId = entity.GetTypedColumnValue<Guid>("BtcOrderId");

                var lotInPrescript = BtcEntityHelperBase.GetEntities("BtcLot",
                    new Dictionary<string, object>
                    {
                        {"BtcLotNakaz", entity.PrimaryColumnValue}
                    }, entity.UserConnection);

                foreach (var lot in lotInPrescript)
                {
                    lot.SetColumnValue("BtcOrderStageId", entity.GetColumnValue("BtcOrderStageId"));
                    lot.UseAdminRights = false;
                    lot.Save(false);
                }

                if (stageId == new Guid("095b5063-1ffd-4118-a860-a2c35739fb79") && orderId != Guid.Empty)//Затвердженый
                {
                    var allOrderProduct = BtcEntityHelperBase.GetEntities("OrderProduct",
                        new Dictionary<string, object>
                        {
                                {"Order", orderId}
                        }, entity.UserConnection).ToList();

                    ChangeProductAndLotInOrder(allOrderProduct, lotInPrescript, entity.UserConnection);

                    var ownerId = entity.GetTypedColumnValue<Guid>("BtcResponsibleId");

                    var userEntity = BtcEntityHelperBase.GetEntity("SysAdminUnit",
                        new Dictionary<string, object>
                        {
                            {"Contact", ownerId}
                        }, new List<string>(), entity.UserConnection);
                    if (userEntity != null)
                    {
                        foreach (var lot in lotInPrescript)
                        {
                            DeleteLotRight(lot.PrimaryColumnValue, userEntity.PrimaryColumnValue, entity.UserConnection);
                        }
                    }
                }
            }
            var userId = entity.UserConnection.CurrentUser.Id;
            var messageJson = JsonConvert.SerializeObject(new { userId = userId });

            Terrasoft.Configuration.MsgChannelUtilities.PostMessageToAll("BtcMTSFERPrescriptReload", messageJson);
        }

        private void SetName(Entity entity)
        {
            var lastPrescript = Btech.Base.Entities.BtcEntityHelperBase.GetLastEntity(
                "BtcPrescript",
                new Dictionary<string, object>(),
                entity.UserConnection);
            if (lastPrescript != null)
            {
                var dateLastPrescript = lastPrescript.GetTypedColumnValue<DateTime>("CreatedOn");
                if (dateLastPrescript.Year != DateTime.Now.Year)
                {
                    Btech.BtcSysSettingsHelper.SetSysSettingsValue("BtcPrescriptLastNumber", 0, entity.UserConnection);
                }
            }

            var userTask = new GenerateSequenseNumberUserTask(entity.UserConnection);
            var number = userTask.GenerateSequenseNumber(entity.Schema, entity.UserConnection);
            entity.SetColumnValue("BtcName", number + $"-{DateTime.Now.Year}");
        }

        private void ChangeProductAndLotInOrder(IEnumerable<Entity> allOrderProduct, IEnumerable<Entity> lotInPrescript, UserConnection userConnection)
        {
            foreach (var newLot in lotInPrescript)
            {
                var mainDialInLot = BtcEntityHelperBase.GetEntities("BtcMainDial",
                    new Dictionary<string, object>
                    {
                        { "BtcLotVNabore", newLot.PrimaryColumnValue}
                    }, new List<string> { "BtcMainDialBase.BtcNomenclature" }, userConnection);

                var changeLotInOrderProducts = allOrderProduct
                    .Where(x => x.GetTypedColumnValue<Guid>("BtcLotId") == newLot.GetTypedColumnValue<Guid>("BtcLotBaseId"));
                foreach (var item in changeLotInOrderProducts)
                {
                    var product = mainDialInLot
                        .FirstOrDefault(x => x.GetTypedColumnValue<Guid>("BtcMainDialBase_BtcNomenclatureId") ==
                                             item.GetTypedColumnValue<Guid>("ProductId"));
                    if (product != null)
                    {
                        item.SetColumnValue("BtcLotId", newLot.PrimaryColumnValue);
                        item.SetColumnValue("Quantity", product.GetTypedColumnValue<double>("BtcNumber"));
                        item.SetColumnValue("Price", product.GetTypedColumnValue<double>("BtcOldPrice"));
                        item.SetColumnValue("DiscountPercent", product.GetTypedColumnValue<double>("BtcDiscountPercentage"));
                        item.SetColumnValue("DiscountAmount", product.GetTypedColumnValue<double>("BtcDiscountSum"));
                        item.SetColumnValue("BtcNacinca1", product.GetTypedColumnValue<double>("BtcNacinca1"));
                        item.SetColumnValue("BtcNacinca2", product.GetTypedColumnValue<double>("BtcNacinca2"));
                        item.SetColumnValue("Amount", product.GetTypedColumnValue<double>("BtcPriceWithPDV"));
                        item.SetColumnValue("TaxAmount", product.GetTypedColumnValue<double>("BtcSumPDV"));
                        item.SetColumnValue("BtcPeriod", product.GetTypedColumnValue<int>("BtcPeriod"));
                        item.SetColumnValue("BtcPeriodPlus", product.GetTypedColumnValue<int>("BtcPeriodPlus"));
                        item.SetColumnValue("BtcInterval", product.GetTypedColumnValue<int>("BtcInterval"));
                        item.SetColumnValue("BtcAccessCode", product.GetTypedColumnValue<string>("BtcComponentAccessCode"));
                        item.SetColumnValue("ProductId", product.GetTypedColumnValue<Guid>("BtcNomenclatureId"));
                        item.UseAdminRights = false;
                        item.Save(false);
                    }
                }
            }
        }

        private void DeleteLotRight(Guid recordId, Guid sysAdminUnitId, UserConnection userConnection)
        {
            try
            {
                userConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(sysAdminUnitId, "BtcLot",
                    recordId, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Deny);
                userConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(sysAdminUnitId, "BtcLot",
                    recordId, EntitySchemaRecordRightOperation.Edit, EntitySchemaRecordRightLevel.Deny);
                userConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(sysAdminUnitId, "BtcLot",
                    recordId, EntitySchemaRecordRightOperation.Delete, EntitySchemaRecordRightLevel.Deny);
            }
            catch (Exception ex)
            {
                LogManager.GetLogger("Error").Error(ex.Message, ex);
            }
        }
    }
}
