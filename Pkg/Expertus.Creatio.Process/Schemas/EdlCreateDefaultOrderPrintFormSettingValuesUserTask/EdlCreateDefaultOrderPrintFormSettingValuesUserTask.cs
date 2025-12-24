using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    /// <exclude/>
    public partial class EdlCreateDefaultOrderPrintFormSettingValuesUserTask
    {
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            var command = new CreateDefaultOrderPrintFormSettingValuesUserTaskRequest
            {
                OrderId = OrderId,
                PrintForms = PrintForms
            };
            var result = mediator.Send(command, context.CancellationToken);
            Success = result.Success;
            Error = result.Error;

            return true;
        }
    }
}

