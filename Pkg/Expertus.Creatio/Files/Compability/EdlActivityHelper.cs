using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Compability;

namespace Expertus.Creatio.Compability
{
    public class EdlActivityHelper : BtcActivityHelper, IActivityHelper
    {
        public EdlActivityHelper(IUserContext userContext) : base(userContext.Connection)
        {
        }
    }
}
