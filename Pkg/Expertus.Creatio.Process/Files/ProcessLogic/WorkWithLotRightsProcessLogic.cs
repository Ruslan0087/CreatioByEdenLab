using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Threading;
using Terrasoft.Core;

namespace Expertus.Creatio.Process.ProcessLogic
{
    public class WorkWithLotRightsProcessLogic : ProcessLogicBase
    {
        public WorkWithLotRightsProcessLogic(UserConnection userConnection) : base(userConnection)
        {
        }

        public void GrantRights(DateTime startDate, CancellationToken cancellationToken)
        {
            AsyncPump.Run(async () =>
            {
                var service = ServiceProvider.GetRequiredService<ILotsService>();
                await service.GrantLotsRightsAsync(startDate, cancellationToken);
            });
        }

        public void RevokeRights(DateTime endDate, CancellationToken cancellationToken)
        {
            AsyncPump.Run(async () =>
            {
                var service = ServiceProvider.GetRequiredService<ILotsService>();
                await service.RevokeLotsRightsAsync(endDate, cancellationToken);
            });
        }
    }
}
