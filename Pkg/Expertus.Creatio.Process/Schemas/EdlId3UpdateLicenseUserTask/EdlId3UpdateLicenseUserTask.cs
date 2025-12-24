namespace Terrasoft.Core.Process.Configuration
{
    using Edenlab.Creatio.Process;
    using Expertus.Creatio.Process.UserTasks;
	using Terrasoft.Core.Process;

	#region Class: EdlId3UpdateLicenseUserTask

	/// <exclude/>
	public partial class EdlId3UpdateLicenseUserTask
	{
		protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            var result = mediator.Send(new Id3UpdateLicenseUserTaskCommand
            {
                LicenseId = License
            });
            Success = result.Success;
            Error = result.Error;

            return true;
        }
	}

	#endregion

}

