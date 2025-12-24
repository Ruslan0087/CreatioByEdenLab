using System;
using System.Collections.Generic;
using Terrasoft.Core.Entities;

namespace Terrasoft.Configuration
{
    public partial class ContactCommunication_Expertus_CreatioEventsProcess<TEntity>
    {
        private readonly Guid _primaryEmailId = new Guid("3f2d0f43-eab9-4025-8a87-6936abe598fd");

        public override KeyValuePair<string, bool> GetActualContactEmail(Guid contactId)
        {
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "ContactCommunication")
            {
                RowCount = 1,
                UseAdminRights = false
            };
            var nonActualColumn = esq.AddColumn("NonActual").OrderByAsc(1);
            esq.AddColumn("Primary").OrderByDesc(2);
            esq.AddColumn("CreatedOn").OrderByDesc(3);
            var numberColumn = esq.AddColumn("Number");
            esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Contact", contactId));
            esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "CommunicationType", _primaryEmailId));
            var entity = esq.GetEntityCollection(UserConnection).First?.Value;
            if (entity is null)
            {
                return default;
            }

            return new KeyValuePair<string, bool>(
                entity.GetTypedColumnValue<string>(numberColumn.Name),
                entity.GetTypedColumnValue<bool>(nonActualColumn.Name));
        }
    }
}
