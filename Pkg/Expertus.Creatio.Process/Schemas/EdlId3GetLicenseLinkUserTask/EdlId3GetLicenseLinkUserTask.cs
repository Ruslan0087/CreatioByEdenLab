namespace Terrasoft.Core.Process.Configuration
{
    using Edenlab.Creatio.Process;
    using Expertus.Creatio.Process.UserTasks;
    using System;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Globalization;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;
	using Terrasoft.Core.DB;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Process;

	#region Class: EdlId3GetLicenseLinkUserTask

	/// <exclude/>
	public partial class EdlId3GetLicenseLinkUserTask
	{
        protected override bool InternalExecute(ProcessExecutingContext context)
        {
            var mediator = new ExpertusUserTaskMediator(context.UserConnection);
            var result = mediator.Send(new Id3GetLicenseLinkUserTaskCommand
            {
                LicenseId = LicenseId
            });

            Success = result.Success;
            Error = result.Error;

            return true;
        }
    }

	#endregion

}

