using Edenlab.Creatio.Process;
using Expertus.Creatio.Core.Features.OrderProducts.Queries;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    public class SetDateFinishOrderProductUserTaskRequest : IUserTaskRequest<DateTime?>
    {
        public Guid OrderProductId { get; set; }
        public int Interval{ get; set; }
        public Guid? LotId{ get; set; }
        public Guid OrderId { get; set; }
        public Guid? ProductId { get; set; }
        public DateTime StartDate { get; set; }
    }

    public class SetDateFinishOrderProductUserTask : IUserTaskRequestHandler<SetDateFinishOrderProductUserTaskRequest, DateTime?>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<SetDateFinishOrderProductUserTask> _logger;

        public SetDateFinishOrderProductUserTask(
            IMediator mediator,
            ILogger<SetDateFinishOrderProductUserTask> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task<DateTime?> HandleAsync(SetDateFinishOrderProductUserTaskRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _mediator.Send(new CalculateOrderProductEndDateQuery
                {
                    Interval = request.Interval,
                    LotId = request.LotId,
                    OrderId = request.OrderId,
                    ProductId = request.ProductId,
                    StartDate = request.StartDate
                });

                return result;
            }
            catch (Exception e)
            {
                _logger.LogWarning(
                    e,
                    "Error during calculation end date of order product {Id}",
                    request.OrderProductId);

                return null;
            }
        }
    }
}
