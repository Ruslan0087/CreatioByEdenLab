using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    public class ScheduleMaintenanceUserTaskRequest : IUserTaskRequest<bool>
    {
    }

    public class ScheduleMaintenanceUserTask : IUserTaskRequestHandler<ScheduleMaintenanceUserTaskRequest, bool>
    {
        private readonly IMaintenanceService _maintenanceService;

        public ScheduleMaintenanceUserTask(IMaintenanceService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        public Task<bool> HandleAsync(
            ScheduleMaintenanceUserTaskRequest request,
            CancellationToken cancellationToken = default)
        {
            _maintenanceService.ScheduleMaintenance();
            return Task.FromResult(true);
        }
    }
}
