namespace Terrasoft.Core.Process.Configuration
{
    using Edenlab.Creatio.Process;
    using Expertus.Creatio.Process.UserTasks;
	using Terrasoft.Core.Process;

	#region Class: EdlId3ChangeEmailUserTask

	/// <exclude/>
	public partial class EdlId3ChangeEmailUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);

            var result = mediator.Send(new Id3ChangeEmailUserTaskCommand
            {
                ContactId = Contact
            }, context.CancellationToken);
            Success = result.Success;
            Error = result.Error;

            return true;
        }
    }

	#endregion

}

