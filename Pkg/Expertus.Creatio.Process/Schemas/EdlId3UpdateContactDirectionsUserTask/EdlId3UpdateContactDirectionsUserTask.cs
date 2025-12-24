using Edenlab.Creatio.Process;
using Expertus.Creatio.Process.UserTasks;

namespace Terrasoft.Core.Process.Configuration
{
    public partial class EdlId3UpdateContactDirectionsUserTask
	{
		protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);

            var result = mediator.Send(new Id3UpdateContactDirectionsUserTaskCommand
            {
                ContactId = Contact
            }, context.CancellationToken);
            Success = result.Success;
            Error = result.Error;

            return true;
        }
	}
}

