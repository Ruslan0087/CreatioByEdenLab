using Btech.Base.Entities;
using System;
using System.Linq;
using Terrasoft.Configuration.ESN;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core.Factories;

namespace Terrasoft.Configuration
{
    [EntityEventListener(SchemaName = "Account")]
    public class BtcAccountEvents : BaseEntityEventListener
    {
        public override void OnUpdated(object sender, EntityAfterEventArgs e)
        {
            var entity = (Entity)sender;

            if (e.ModifiedColumnValues.Any(x => x.Name == "Name"))
            {
                var newName = entity.GetTypedColumnValue<string>("Name");
                var oldName = (string)e.ModifiedColumnValues.FindByName("Name").OldValue;
                var message = $"Назва змінена з: {oldName}, на: {newName}";
                SetToESNAboutChangeColumn(entity, message);
            }
            
            if (e.ModifiedColumnValues.Any(x => x.Name == "BtcDRFO1"))
            {
                var newDRFO = entity.GetTypedColumnValue<string>("BtcDRFO1");
                var oldDRFO = (string)e.ModifiedColumnValues.FindByName("BtcDRFO1").OldValue;
                var message = $"Код по ДРФО змінений з: {oldDRFO}, на: {newDRFO}";
                SetToESNAboutChangeColumn(entity, message);
            }

            if (e.ModifiedColumnValues.Any(x => x.Name == "BtcEDRPOU1"))
            {
                var newEDRPOU = entity.GetTypedColumnValue<string>("BtcEDRPOU1");
                var oldEDRPOU = (string)e.ModifiedColumnValues.FindByName("BtcEDRPOU1").OldValue;
                var message = $"ЄДРПОУ змінений з: {oldEDRPOU}, на: {newEDRPOU}";
                SetToESNAboutChangeColumn(entity, message);
            }

            if (e.ModifiedColumnValues.Any(x => x.Name == "BtcCorporateClient"))
            {
                var newCorporateClient = entity.GetTypedColumnValue<bool>("BtcCorporateClient");
                var oldCorporateClient = (bool)e.ModifiedColumnValues.FindByName("BtcCorporateClient").OldValue;
                var message = $"Корпоративний клієнт змінений з: {oldCorporateClient}, на: {newCorporateClient}";
                SetToESNAboutChangeColumn(entity, message);
            }
            
            if (e.ModifiedColumnValues.Any(x => x.Name == "BtcEnterpriseTypeId"))
            {
                var newBtcEnterpriseType = entity.GetTypedColumnValue<Guid>("BtcEnterpriseTypeId");
                var oldBtcEnterpriseType = (Guid?)e.ModifiedColumnValues.FindByName("BtcCorporateClient").OldValue ?? Guid.Empty;
                var newBtcEnterpriseTypeEnt = BtcEntityHelperBase.GetEntity("BtcEnterpriseTypesLookup", newBtcEnterpriseType, entity.UserConnection);
                var oldBtcEnterpriseTypeEnt = BtcEntityHelperBase.GetEntity("BtcEnterpriseTypesLookup", oldBtcEnterpriseType, entity.UserConnection);

                var message = $"Тип підприємства змінений з: {oldBtcEnterpriseTypeEnt?.GetTypedColumnValue<string>("Name")}, на: {newBtcEnterpriseTypeEnt?.GetTypedColumnValue<string>("Name")}";
                SetToESNAboutChangeColumn(entity, message);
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
    }
}
