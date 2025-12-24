using Expertus.Creatio.Core.Features.Logs.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using Quartz;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Jobs;

public class ClearBaseLogsJob : IJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<ClearBaseLogsJob> _logger;

    public ClearBaseLogsJob(
        IMediator mediator,
        ILogger<ClearBaseLogsJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting ClearBaseLogsJob job...");
        await _mediator.Send(new ClearBaseLogsCommand(), context.CancellationToken);
    }
}
