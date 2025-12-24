using Edenlab.Creatio.Process;
using Expertus.Creatio.Core.Features.Orders.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class CreateDefaultOrderPrintFormSettingValuesUserTaskRequest : IUserTaskRequest<(bool Success, string Error)>
    {
        public Guid OrderId { get; set; }
        public ICompositeObjectList<ICompositeObject> PrintForms { get; set; }
    }


    internal class CreateDefaultOrderPrintFormSettingValuesUserTask
        : IUserTaskRequestHandler<CreateDefaultOrderPrintFormSettingValuesUserTaskRequest, (bool Success, string Error)>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CreateDefaultOrderPrintFormSettingValuesUserTask> _logger;

        public CreateDefaultOrderPrintFormSettingValuesUserTask(
            IMediator mediator,
            ILogger<CreateDefaultOrderPrintFormSettingValuesUserTask> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task<(bool Success, string Error)> HandleAsync(CreateDefaultOrderPrintFormSettingValuesUserTaskRequest request,
            CancellationToken cancellationToken = new CancellationToken())
        {
            var exceptions = new List<Exception>();
            var printFormsDto = request.PrintForms.Select(x => x as IDictionary<string, object>);
            foreach (var printForm in printFormsDto)
            {
                try
                {
                    var printFormId = (Guid?)printForm?["PrintFormId"];
                    if (printFormId is null)
                    {
                        throw new ArgumentNullException(nameof(printFormId));
                    }

                    var command = new CreateDefaultOrderPrintFormSettingValuesCommand(request.OrderId, printFormId.Value);
                    await _mediator.Send(command, cancellationToken);
                }
                catch (Exception ex)
                {
                    exceptions.Add(ex);
                }
            }
            if (exceptions.Count == 0)
            {
                return (true, null);
            }

            var exception = new AggregateException(exceptions);
            _logger.LogError(exception,
                "One or more errors occurred while creating default print form settings values for the order with {@OrderId}",
                request.OrderId);

            return (false, $"One or more errors occurred while creating default print form settings values for the order with {request.OrderId}");
        }
    }
}
