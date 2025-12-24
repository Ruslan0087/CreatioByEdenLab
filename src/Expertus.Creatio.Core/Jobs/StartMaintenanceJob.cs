using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Jobs;

public class StartMaintenanceJob : IJob
{
    private readonly IMaintenanceService _maintenanceService;
    private readonly ILogger<StartMaintenanceJob> _logger;

    public StartMaintenanceJob(
        IMaintenanceService maintenanceService,
        ILogger<StartMaintenanceJob> logger)
    {
        _maintenanceService = maintenanceService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting maintenance job...");
        try
        {
            await _maintenanceService.StartMaintenanceAsync(context.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Maintenance job failed");
        }
    }
}
