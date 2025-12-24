using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    public partial class EdlEsputnikAddUpdateContactUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);

            var result = mediator.Send(new EsputnikAddUpdateContactUserTaskCommand
            {
                ContactId = Contact,
                DirectionId = Direction
            }, context.CancellationToken);
            Success = result.Success;
            Error = result.Error;

            return true;
        }
	}
}

