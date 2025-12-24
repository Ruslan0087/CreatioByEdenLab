using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    /// <exclude/>
    public partial class EdlDetermineOrderPrintFormsUserTask
    {
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            PrintForms = mediator.Send(new DetermineOrderPrintFormsUserTaskRequest(OrderId, Contracts),
                context.CancellationToken);
            return true;
        }

    }
}
