using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    public partial class EdlScheduleMaintenanceUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            mediator.Send(new ScheduleMaintenanceUserTaskRequest(), context.CancellationToken);
            return true;
        }
    }
}

