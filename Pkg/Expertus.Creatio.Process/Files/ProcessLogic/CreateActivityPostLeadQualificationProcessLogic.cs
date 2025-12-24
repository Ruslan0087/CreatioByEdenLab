using Edenlab.Creatio.Process;
using Expertus.Creatio.Core.Features.Leads.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Threading;
using Terrasoft.Core;

namespace Expertus.Creatio.Process.ProcessLogic
{
    public class CreateActivityPostLeadQualificationProcessLogic : ProcessLogicBase
    {
        private readonly IMediator _mediator;

        public CreateActivityPostLeadQualificationProcessLogic(UserConnection userConnection)
            : base(userConnection)
        {
            _mediator = ServiceProvider.GetRequiredService<IMediator>();
        }

        public bool NeedSkipCreatingActivity(Guid leadId, CancellationToken cancellationToken)
        {
            return AsyncPump.Run(async () =>
                await _mediator.Send(new NeedSkipCreateLeadActivityQuery(leadId), cancellationToken));
        }
    }
}
