using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    public partial class EdlEsputnikProcessContactActivitiesUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            mediator.Send(new EsputnikProcessContactActivitiesUserTaskRequest(DateFrom), context.CancellationToken);
            return true;
        }
    }
}

