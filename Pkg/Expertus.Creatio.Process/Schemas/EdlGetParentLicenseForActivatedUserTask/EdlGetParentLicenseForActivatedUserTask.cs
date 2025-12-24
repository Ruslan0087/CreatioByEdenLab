namespace Terrasoft.Core.Process.Configuration
{
    using Terrasoft.Core.Process;
	using Edenlab.Creatio.Process;
    using Expertus.Creatio.Process.UserTasks;

    #region Class: EdlGetParentLicenseForActivatedUserTask

	/// <exclude/>
	public partial class EdlGetParentLicenseForActivatedUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);

            ParentLicense = mediator.Send(new GetParentLicenseForActivatedUserTaskQuery
            {
                LicenseId = License
            }, context.CancellationToken);

            return true;
        }
	}

	#endregion

}
