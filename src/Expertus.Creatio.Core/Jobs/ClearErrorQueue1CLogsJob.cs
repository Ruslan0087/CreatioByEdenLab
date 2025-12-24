using Expertus.Creatio.Core.Features.Logs.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using Quartz;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Jobs;

public class ClearErrorQueue1CLogsJob : IJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<ClearErrorQueue1CLogsJob> _logger;

    public ClearErrorQueue1CLogsJob(
        IMediator mediator,
        ILogger<ClearErrorQueue1CLogsJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting ClearErrorQueue1CJob job...");

        await _mediator.Send(new ClearErrorQueue1CLogsCommand(), context.CancellationToken);

        _logger.LogInformation("ClearErrorQueue1CJob job ended");
    }
}
