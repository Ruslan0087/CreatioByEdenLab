using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Services;

public class LeadsService : ILeadsService
{
    private readonly ILeadsRepository _leadsRepository;
    private readonly IActivitiesRepository _activitiesRepository;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<LeadsService> _logger;

    public LeadsService(
        ILeadsRepository leadsRepository,
        IActivitiesRepository activitiesRepository,
        ISysSettingsService sysSettingsService,
        IDateTimeService dateTimeService,
        ILogger<LeadsService> logger)
    {
        _leadsRepository = leadsRepository;
        _activitiesRepository = activitiesRepository;
        _sysSettingsService = sysSettingsService;
        _dateTimeService = dateTimeService;
        _logger = logger;
    }

    public async Task ArchiveAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var deactivationPeriod = _sysSettingsService.GetValue<int>(SysSettingsConst.BtcNumberDaysDeactivateLeadsAndActivities);
            var limitDate = _dateTimeService.UtcNow.AddDays(-deactivationPeriod);
            await _leadsRepository.ArchiveAsync(limitDate);
            await _activitiesRepository.ArchiveAsync(limitDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during archiving leads");
        }
    }
}
