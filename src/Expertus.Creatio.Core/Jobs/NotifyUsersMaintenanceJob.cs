using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Jobs;

public class NotifyUsersMaintenanceJob : IJob
{
    private readonly IMaintenanceService _maintenanceService;
    private readonly ILogger<NotifyUsersMaintenanceJob> _logger;

    public NotifyUsersMaintenanceJob(
        IMaintenanceService maintenanceService,
        ILogger<NotifyUsersMaintenanceJob> logger)
    {
        _maintenanceService = maintenanceService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting maintenance notification job...");
        try
        {
            var maintenanceDateTime = context.JobDetail.JobDataMap.GetDateTimeValue("MaintenanceDateTime");
            await _maintenanceService.NotifyUsersAsync(maintenanceDateTime, context.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Maintenance notification job failed");
        }
    }
}
