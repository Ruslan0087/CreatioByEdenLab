using System.Linq;

namespace Terrasoft.Configuration
{
    public partial class Account_BtechMTSFEREventsProcess<TEntity>
    {
        bool addressChanged;
        
        public override void InitializeCommunicationSynchronizer()
        {
            if (Entity.GetChangedColumnValues().Any(x => x.Name == "Address"))
            {
                addressChanged = true;
            }
            base.InitializeCommunicationSynchronizer();
        }

        public override bool SynchronizeAddress()
        {
            if (addressChanged)
            {
                addressChanged = false;
                return base.SynchronizeAddress();
            }
            return true;
        }
    }
}
