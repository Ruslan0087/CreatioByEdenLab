using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IMaintenanceService
{
    void ScheduleMaintenance();

    Task StartMaintenanceAsync(CancellationToken cancellationToken = default);

    Task NotifyUsersAsync(DateTime maintenanceDateTime, CancellationToken cancellationToken = default);

    void CancelMaintenance();
}
