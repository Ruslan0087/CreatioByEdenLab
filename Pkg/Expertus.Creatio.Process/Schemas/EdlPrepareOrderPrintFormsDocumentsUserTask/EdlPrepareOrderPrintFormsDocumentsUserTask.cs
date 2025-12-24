using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    /// <exclude/>
    public partial class EdlPrepareOrderPrintFormsDocumentsUserTask
    {
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            var command = new PrepareOrderPrintFormsDocumentsUserTaskRequest
            {
                OrderId = OrderId,
                PrintForms = PrintForms,
                FileExtensionId = FileExtensionId
            };
            var result = mediator.Send(command, context.CancellationToken);
            Success = result.Success;
            Error = result.Error;

            return true;
        }
    }
}

