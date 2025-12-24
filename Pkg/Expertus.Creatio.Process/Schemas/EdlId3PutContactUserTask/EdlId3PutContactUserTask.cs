namespace Terrasoft.Core.Process.Configuration
{
    using Edenlab.Creatio.Process;
    using Expertus.Creatio.Process.UserTasks;
	using Terrasoft.Core.Process;

	#region Class: EdlId3PutContactUserTask

	/// <exclude/>
	public partial class EdlId3PutContactUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            var result = mediator.Send(new Id3PutContactUserTaskCommand
            {
                ContactId = Contact
            });
            Success = result.Success;
            Error = result.Error;

            return true;
        }
    }

	#endregion

}

