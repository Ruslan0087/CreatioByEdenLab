using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Compability;
using Terrasoft.Configuration;

namespace Expertus.Creatio.Compability
{
    public class EdlDeduplicationActionHelper : DeduplicationActionHelper, IDeduplicationActionHelper
    {
        public EdlDeduplicationActionHelper(string schemaName, IUserContext userContext)
            : base(schemaName, userContext.Connection)
        {
        }
    }
}
