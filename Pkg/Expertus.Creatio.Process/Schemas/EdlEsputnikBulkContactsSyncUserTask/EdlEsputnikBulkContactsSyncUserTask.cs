using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    public partial class EdlEsputnikBulkContactsSyncUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            mediator.Send(new EsputnikBulkContactsSyncUserTaskRequest(), context.CancellationToken);
            return true;
        }
    }
}
