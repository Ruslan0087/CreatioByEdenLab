using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Scheduler;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Jobs;
using Expertus.Creatio.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Services;

public class MaintenanceService : IMaintenanceService
{
    private readonly ILiveUpdatesService _liveUpdatesService;
    private readonly IDateTimeService _dateTimeService;
    private readonly ISchedulerService _schedulerService;
    private readonly IDbContext _dbContext;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly ISessionService _sessionService;
    private const string MaintenanceJobGroup = "Maintenance";

    public MaintenanceService(
        ILiveUpdatesService liveUpdatesService,
        IDateTimeService dateTimeService,
        ISchedulerService schedulerService,
        IDbContext dbContext,
        ISysSettingsService sysSettingsService,
        ISessionService sessionService)
    {
        _liveUpdatesService = liveUpdatesService;
        _dateTimeService = dateTimeService;
        _schedulerService = schedulerService;
        _dbContext = dbContext;
        _sysSettingsService = sysSettingsService;
        _sessionService = sessionService;
    }

    public void ScheduleMaintenance()
    {
        var maintenanceDateTime = _dateTimeService.UserTime.AddMinutes(11);
        ScheduleNotificationJobs(maintenanceDateTime);
        ScheduleStartJob(maintenanceDateTime);
    }

    public async Task NotifyUsersAsync(DateTime maintenanceDateTime, CancellationToken cancellationToken = default)
    {
        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.MaintenanceMode))
        {
            throw new BusinessException("Maintenance is already in progress.");
        }

        await _liveUpdatesService.Broadcast(
            "ShowMaintenanceNotificationMessage",
            new { maintenanceDateTime },
            cancellationToken);
    }

    public async Task StartMaintenanceAsync(CancellationToken cancellationToken = default)
    {
        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.MaintenanceMode))
        {
            throw new BusinessException("Maintenance is already in progress.");
        }

        await LogoutUsersAsync(cancellationToken);
        SwitchMaintenanceMode(true);
    }

    public void CancelMaintenance()
    {
        _schedulerService.CancelJobs(MaintenanceJobGroup);
        SwitchMaintenanceMode(false);
    }

    private void ScheduleNotificationJobs(DateTime maintenanceDateTime)
    {
        ScheduleNotificationJob(_dateTimeService.UserTime.AddMinutes(1), maintenanceDateTime);
        ScheduleNotificationJob(_dateTimeService.UserTime.AddMinutes(5), maintenanceDateTime);
    }

    private void ScheduleStartJob(DateTime maintenanceDateTime)
    {
        _schedulerService.ScheduleOneTimeJob<StartMaintenanceJob>(
            new DateTimeOffset(maintenanceDateTime),
            jobName: $"StartMaintenance_{Guid.NewGuid()}",
            jobGroup: MaintenanceJobGroup);
    }

    private void ScheduleNotificationJob(DateTime notificationDateTime, DateTime maintenanceDateTime)
    {
        _schedulerService.ScheduleOneTimeJob<NotifyUsersMaintenanceJob>(
            new DateTimeOffset(notificationDateTime),
            jobName: $"MaintenanceNotification_{Guid.NewGuid()}",
            jobGroup: MaintenanceJobGroup,
            new Dictionary<string, object>
            {
                ["MaintenanceDateTime"] = maintenanceDateTime.ToString(CultureInfo.InvariantCulture)
            });
    }

    private async Task LogoutUsersAsync(CancellationToken cancellationToken = default)
    {
        var sessions = await GetActiveSessionsAsync(cancellationToken);
        if (sessions.Count == 0)
        {
            return;
        }

        await _sessionService.ExpireAsync(sessions, cancellationToken);
    }

    private async Task<IList<string>> GetActiveSessionsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SysUserSessions
            .Where(x => x.SessionEndDate == null &&
                !x.SysUser!.SysUserInRoles.Any(y => y.SysUserId == x.SysUserId &&
                    y.SysRoleId == DbConst.SysAdminUnit.SystemAdministrators))
            .Select(x => x.SessionId!)
            .ToListAsync(cancellationToken);
    }

    private void SwitchMaintenanceMode(bool value)
    {
        _sysSettingsService.SetValue(SysSettingsConst.MaintenanceMode, value);
    }
}
