using Edenlab.Creatio.Process;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class MergeContractsFromOrderUserTaskRequest : IUserTaskRequest<ICompositeObjectList<ICompositeObject>>
    {
        public Guid OrderId { get; }

        public MergeContractsFromOrderUserTaskRequest(Guid orderId)
        {
            OrderId = orderId;
        }
    }

    internal class MergeContractsFromOrderUserTask
        : IUserTaskRequestHandler<MergeContractsFromOrderUserTaskRequest, ICompositeObjectList<ICompositeObject>>
    {
        private readonly IMediator _mediator;

        public MergeContractsFromOrderUserTask(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ICompositeObjectList<ICompositeObject>> HandleAsync(
            MergeContractsFromOrderUserTaskRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await _mediator.Send(new MergeContractsFromOrderCommand(request.OrderId), cancellationToken);
            return new CompositeObjectList<CompositeObject>(result.Select(x => new CompositeObject(x)));
        }
    }
}
