using Edenlab.Creatio.Process;
using Expertus.Creatio.Core.Features.Orders.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class DetermineOrderPrintFormsUserTaskRequest : IUserTaskRequest<ICompositeObjectList<ICompositeObject>>
    {
        public Guid OrderId { get; }
        public ICompositeObjectList<ICompositeObject> Contracts { get; }

        public DetermineOrderPrintFormsUserTaskRequest(Guid orderId, ICompositeObjectList<ICompositeObject> contracts)
        {
            OrderId = orderId;
            Contracts = contracts;
        }
    }


    internal class DetermineOrderPrintFormsUserTask
        : IUserTaskRequestHandler<DetermineOrderPrintFormsUserTaskRequest, ICompositeObjectList<ICompositeObject>>
    {
        private readonly IMediator _mediator;

        public DetermineOrderPrintFormsUserTask(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ICompositeObjectList<ICompositeObject>> HandleAsync(DetermineOrderPrintFormsUserTaskRequest request,
            CancellationToken cancellationToken = new CancellationToken())
        {
            var contractsDto = request.Contracts.Select(x => x as IDictionary<string, object>);
            var result = await _mediator.Send(new DetermineOrderPrintFormsCommand(request.OrderId, contractsDto), cancellationToken);
            return new CompositeObjectList<CompositeObject>(result.Select(x => new CompositeObject(x)));
        }
    }
}

