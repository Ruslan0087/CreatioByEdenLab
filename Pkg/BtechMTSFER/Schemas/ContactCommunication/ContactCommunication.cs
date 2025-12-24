using System;
using System.Collections.Generic;

namespace Terrasoft.Configuration
{
    public partial class ContactCommunication_BtechMTSFEREventsProcess<TEntity>
    {
        public override Dictionary<string, string> GetColumnNameByCommunicationType(Guid communicationType)
        {
            var values = base.GetColumnNameByCommunicationType(communicationType);
            switch (communicationType.ToString())
            {
                case CommunicationTypeConsts.EmailId:
                    values["TypeColumnName"] = string.Empty;
                    break;
                case var r when r == new Guid("3f2d0f43-eab9-4025-8a87-6936abe598fd").ToString():
                    values["TypeColumnName"] = "Email";
                    break;
            }
            return values;
        }
    }
}
