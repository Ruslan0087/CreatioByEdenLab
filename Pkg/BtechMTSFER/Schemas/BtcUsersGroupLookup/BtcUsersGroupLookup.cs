namespace Terrasoft.Configuration
{

	using Newtonsoft.Json;
	using Newtonsoft.Json.Linq;
	using System;
	using System.Linq;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Drawing;
	using System.Globalization;
	using System.IO;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;
	using Terrasoft.Core.Entities;
	using Terrasoft.Core.Process;
	using Terrasoft.Core.Process.Configuration;
	using Btech.Base.Entities;
	using Btech.Base.Log;
    using global::Common.Logging;

    #region Class: BtcUsersGroupLookup_BtechMTSFEREventsProcess

    public partial class BtcUsersGroupLookup_BtechMTSFEREventsProcess<TEntity>
	{

		#region Methods: Public

		public virtual void BtcUsersGroupLookupSaving()
		{
			var chengedColumns = Entity.GetChangedColumnValues();
			if(chengedColumns.Any(x => x.Name == "Id"))
			{
				return;
			}
			if( chengedColumns.Any(x => x.Name == "BtcSalesDirectionId")
				|| chengedColumns.Any(x => x.Name == "BtcSalesDirectionHeadId")
				|| chengedColumns.Any(x => x.Name == "BtcSalesGroupHeadId")
				|| chengedColumns.Any(x => x.Name == "BtcSalesUnitId"))
			{
				var contactWhithThisGroup = BtcEntityHelperBase.GetEntities("Contact",
            		new Dictionary<string, object>()
            		{
            		    {"BtcContactUsersGroup3", Entity.PrimaryColumnValue}
            		}, UserConnection);
				if(contactWhithThisGroup != null && contactWhithThisGroup.Count > 0)
				{
                    LogManager.GetLogger("Common").Info($"BtcUsersGroupLookupSaving contactWhithThisGroup.Count = {contactWhithThisGroup.Count}");
					var directionId = Entity.GetColumnValue("BtcSalesDirectionId");
					var directionHeadId = Entity.GetColumnValue("BtcSalesDirectionHeadId");
					var groupHeadId = Entity.GetColumnValue("BtcSalesGroupHeadId");
					var salesUnitId = Entity.GetColumnValue("BtcSalesUnitId");

                    LogManager.GetLogger("Common").Info($"BtcUsersGroupLookupSaving directionId = {directionId} directionHeadId = {directionHeadId} groupHeadId = {groupHeadId} salesUnitId = {salesUnitId}");

					foreach(var contact in contactWhithThisGroup)
					{
						contact.SetColumnValue("BtcSalesDirectionsId", directionId);
						contact.SetColumnValue("BtcSalesDirectionHeadId", directionHeadId);
						contact.SetColumnValue("BtcSalesGroupHeadId", groupHeadId);
						contact.SetColumnValue("BtcSalesUnitId", salesUnitId);
						contact.Save(false);
					}
				}
			}
		}

		#endregion

	}

	#endregion

}

