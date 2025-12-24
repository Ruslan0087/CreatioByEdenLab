using Edenlab.Creatio.Process;
using Expertus.Creatio.Core.Features.Receipts.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Threading;
using Terrasoft.Core;

namespace Expertus.Creatio.Process.ProcessLogic
{
    public class ProcessingNewMainReceiptProcessLogic : ProcessLogicBase
    {
        private readonly IMediator _mediator;

        public ProcessingNewMainReceiptProcessLogic(UserConnection userConnection)
            : base(userConnection)
        {
            _mediator = ServiceProvider.GetRequiredService<IMediator>();
        }

        public Guid FindOrder(Guid receiptId, CancellationToken cancellationToken)
        {
            return AsyncPump.Run(async () =>
                await _mediator.Send(new FindOrderByReceiptPurposeOfPaymentQuery(receiptId), cancellationToken));
        }
    }
}
