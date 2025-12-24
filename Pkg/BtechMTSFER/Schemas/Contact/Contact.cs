using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Core.Entities;

namespace Terrasoft.Configuration
{
    public partial class Contact_BtechMTSFEREventsProcess<TEntity>
    {
        public override bool NamePartColumnChanged(IEnumerable<EntityColumnValue> changedColumns, string namePart)
        {
            if (namePart == "MiddleName")
                return changedColumns.Any(column => {
                    return
                        column.Name == namePart &&
                        column.Value != null &&
                        !column.Value.Equals(column.OldValue);
                });
            else
                return changedColumns.Any(column => {
                    return
                        column.Name == namePart &&
                        column.Value != null &&
                        !string.IsNullOrEmpty(column.Value.ToString()) &&
                        !column.Value.Equals(column.OldValue);
                });
        }

        public override void InitializeCommunicationSynchronizer()
        {
            var communicationColumns = new Dictionary<string, Guid>
            {
                ["Twitter"] = new Guid(CommunicationTypeConsts.TwitterId),
                ["Facebook"] = new Guid(CommunicationTypeConsts.FacebookId),
                ["Email"] = new Guid("3f2d0f43-eab9-4025-8a87-6936abe598fd"),
                ["Skype"] = new Guid(CommunicationTypeConsts.SkypeId),
                ["HomePhone"] = new Guid(CommunicationTypeConsts.HomePhoneId),
                ["MobilePhone"] = new Guid(CommunicationTypeConsts.MobilePhoneId),
                ["Phone"] = new Guid(CommunicationTypeConsts.WorkPhoneId)
            };
            var helper = GetCommunicationSynchronizer();
            helper.InitializeCommunicationItems(communicationColumns);
        }
    }
}
