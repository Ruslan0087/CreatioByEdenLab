using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using Quartz;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Jobs;

public class ProcessId3AutoLoginJob : IJob
{
    private readonly IId3Service _id3Service;
    private readonly ILogger<ProcessId3AutoLoginJob> _logger;

    public ProcessId3AutoLoginJob(
        IId3Service id3Service,
        ILogger<ProcessId3AutoLoginJob> logger)
    {
        _id3Service = id3Service;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogWarning("Starting ProcessId3AutoLoginJob job...");

        await _id3Service.UpdateSendIdAsync(context.CancellationToken);

        _logger.LogWarning("ProcessId3AutoLoginJob ended");
    }
}
