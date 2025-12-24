using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;
using Microsoft.Extensions.Logging;

namespace Terrasoft.Core.Process.Configuration
{
    public partial class EdlMergeContractsFromOrderUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            Result = mediator.Send(new MergeContractsFromOrderUserTaskRequest(OrderId), context.CancellationToken);
            return true;
        }
    }

}

