using Btech.Base.Entities;
using System;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using System.Linq;
using Newtonsoft.Json;

namespace Terrasoft.Configuration
{
    [EntityEventListener(SchemaName = "BtcLot")]
    public class BtcLotEvents : BaseEntityEventListener
    {
        public override void OnInserted(object sender, EntityAfterEventArgs e)
        {
            var entity = (Entity)sender;

            DeleteRight(entity.PrimaryColumnValue, new Guid("63a3b41f-ff47-4404-8e43-981e381019f5"), entity.UserConnection);
        }

        public override void OnSaving(object sender, EntityBeforeEventArgs e)
        {
            var entity = (Entity)sender;

            CheckValidValue(entity);            
            
            var changedColumnValues = entity.GetChangedColumnValues();
            if (changedColumnValues.Any(x => x.Name == "BtcLotNakazId"))
            {
                var nakazId = entity.GetTypedColumnValue<Guid>("BtcLotNakazId");
                if (nakazId != default)
                {
                    var nakazEnt = BtcEntityHelperBase.GetEntity("BtcPrescript", nakazId, entity.UserConnection);
                    if (nakazEnt != null)
                    {
                        var stageId = nakazEnt.GetTypedColumnValue<Guid>("BtcOrderStageId");
                        if (stageId != default)
                        {
                            entity.SetColumnValue("BtcOrderStageId", stageId);
                        }
                    }
                }
            }
        }

        public override void OnSaved(object sender, EntityAfterEventArgs e)
        {
            var entity = (Entity)sender;

            var userId = entity.UserConnection.CurrentUser.Id;
            var messageJson = JsonConvert.SerializeObject(new { userId = userId });

            MsgChannelUtilities.PostMessageToAll("BtcMTSFERLotReload", messageJson);
        }

        private void DeleteRight(Guid recordId, Guid sysAdminUnitId, UserConnection userConnection)
        {
            userConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(sysAdminUnitId, "BtcLot",
                    recordId, EntitySchemaRecordRightOperation.Read, EntitySchemaRecordRightLevel.Deny);
            userConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(sysAdminUnitId, "BtcLot",
                recordId, EntitySchemaRecordRightOperation.Edit, EntitySchemaRecordRightLevel.Deny);
            userConnection.DBSecurityEngine.SetEntitySchemaRecordOperationRightLevel(sysAdminUnitId, "BtcLot",
                recordId, EntitySchemaRecordRightOperation.Delete, EntitySchemaRecordRightLevel.Deny);
        }

        private void CheckValidValue(Entity entity)
        {
            var btcLotDiscount = entity.GetTypedColumnValue<double>("BtcLotDiscount");
            var btcLotSum = entity.GetTypedColumnValue<double>("BtcLotSum");
            var btcLotSumWithDiscount = entity.GetTypedColumnValue<double>("BtcLotSumWithDiscount");

            if (btcLotDiscount < 0)
            {
                entity.SetColumnValue("BtcLotDiscount", 0);
            }
            if (btcLotSum < 0)
            {
                entity.SetColumnValue("BtcLotSum", 0);
            }
            if (btcLotSumWithDiscount < 0)
            {
                entity.SetColumnValue("BtcLotSumWithDiscount", 0);
            }
        }
    }
}
