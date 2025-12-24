using Btech.Base.Entities;
using System;
using System.Linq;
using Terrasoft.Configuration.ESN;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core.Factories;

namespace Terrasoft.Configuration
{
    [EntityEventListener(SchemaName = "ContactCommunication")]
    public class BtcContactCommunicationEvents : BaseEntityEventListener
    {
        public override void OnUpdated(object sender, EntityAfterEventArgs e)
        {
            var entity = (Entity)sender;

            if (e.ModifiedColumnValues.Any(x => x.Name == "Number"))
            {
                var newNumber = entity.GetTypedColumnValue<string>("Number");
                var oldNumber = (string)e.ModifiedColumnValues.GetByName("Number").OldValue;
                var message = $"Значення засобу звязку змінено з: {oldNumber}, на: {newNumber}";
                SetToESNAboutChangeColumn(entity.UserConnection, entity.GetTypedColumnValue<Guid>("ContactId"), message);
            }

            if (e.ModifiedColumnValues.Any(x => x.Name == "CommunicationTypeId"))
            {
                var communicationTypes = FetchCommunicationTypes(entity.UserConnection);
                var newComunicationTypeId = entity.GetTypedColumnValue<Guid>("CommunicationTypeId");
                var oldComunicationTypeId = entity.GetTypedOldColumnValue<Guid>("CommunicationTypeId");
                var message = "Тип засобу звязку змінено з: " +
                              $"{GetCommunicationTypeName(communicationTypes, oldComunicationTypeId)}, на: " +
                              $"{GetCommunicationTypeName(communicationTypes, newComunicationTypeId)}";

                SetToESNAboutChangeColumn(entity.UserConnection, entity.GetTypedColumnValue<Guid>("ContactId"), message);
            }
        }

        private void SetToESNAboutChangeColumn(UserConnection userConnection, Guid contactId, string message)
        {
            var contactSchema = userConnection.EntitySchemaManager.GetInstanceByName("Contact");
            
            var centerFactory = ClassFactory.Get<IEsnCenterFactory>();
            var esnCenter = centerFactory.CreateEsnCenter(userConnection);
            var esnMessage = new EsnWriteMessageDTO
            {
                SchemaUId = contactSchema.UId,
                EntityId = contactId,
                Message = message
            };
            esnCenter.PostMessage(esnMessage);
        }

        private EntityCollection FetchCommunicationTypes(UserConnection userConnection)
        {
            var esq = new EntitySchemaQuery(userConnection.EntitySchemaManager, "CommunicationType")
            {
                UseAdminRights = false,
                PrimaryQueryColumn = { IsAlwaysSelect = true }
            };
            esq.AddColumn("Name");
            return esq.GetEntityCollection(userConnection);
        }

        private string GetCommunicationTypeName(EntityCollection collection, Guid typeId)
        {
            return collection.FirstOrDefault(x => x.PrimaryColumnValue == typeId)?.GetTypedColumnValue<string>("Name");
        }
    }
}
