using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Process;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using Terrasoft.Common.Threading;
using Terrasoft.Core;

namespace Expertus.Creatio.Process.ProcessLogic
{
    public class ReloadOrderDocumentLinkDetailProcessLogic : ProcessLogicBase
    {
        private readonly ILiveUpdatesService _liveUpdatesService;

        public ReloadOrderDocumentLinkDetailProcessLogic(UserConnection userConnection)
            : base(userConnection)
        {
            _liveUpdatesService = ServiceProvider.GetRequiredService<ILiveUpdatesService>();
        }

        public void Reload(Guid orderId, CancellationToken cancellationToken)
        {
            AsyncPump.Run(async () =>
            {
                await _liveUpdatesService.Broadcast(
                    "ReloadOrderDocumentLinkDetailMessage",
                    new { orderId },
                    cancellationToken);
            });
        }
    }
}
