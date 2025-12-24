using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Compability;

namespace Expertus.Creatio.Compability
{
    public class EdlDeduplicationActionHelperFactory : IDeduplicationActionHelperFactory
    {
        private readonly IUserContext _userContext;

        public EdlDeduplicationActionHelperFactory(IUserContext userContext)
        {
            _userContext = userContext;
        }

        public IDeduplicationActionHelper Create(string schemaName)
        {
            return new EdlDeduplicationActionHelper(schemaName, _userContext);
        }
    }
}
