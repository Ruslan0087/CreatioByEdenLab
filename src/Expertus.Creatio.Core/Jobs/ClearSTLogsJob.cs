using Expertus.Creatio.Core.Features.Logs.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using Quartz;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Jobs;

public class ClearSTLogsJob : IJob
{
    private readonly IMediator _mediator;
    private readonly ILogger<ClearSTLogsJob> _logger;

    public ClearSTLogsJob(
        IMediator mediator,
        ILogger<ClearSTLogsJob> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting ClearSTLogsJob job...");
        await _mediator.Send(new ClearSTLogsCommand(), context.CancellationToken);
    }
}
