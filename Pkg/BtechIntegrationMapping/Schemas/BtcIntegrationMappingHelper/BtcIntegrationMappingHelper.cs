using System;
using System.Linq;
using System.Data;
using System.Collections.Generic;

using Terrasoft.Core;

using Btech.Base.Entities;

namespace Btech
{
	public static class BtcIntegrationMappingHelper
	{
		public static void FillIntegrationMappingBPMColumn(UserConnection UserConnection)
		{
			var bpmEntities = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingBPMEntity", null, UserConnection);

			foreach (var bpmEntity in bpmEntities)
			{
				var code = bpmEntity.GetTypedColumnValue<string>("BtcCode");

				var tmpEntity = BtcEntityHelperBase.CreateEntity(code, UserConnection);

				var columns = tmpEntity.Schema.Columns;

				var currBpmColumnEntities = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingBPMColumn", new Dictionary<string, object> { { "BtcIntegrationMappingBPMEntity", bpmEntity.GetTypedColumnValue<Guid>("Id") } }, UserConnection);

				var newColumns = columns.Where(x => currBpmColumnEntities.Where(y => (x.Name == y.GetTypedColumnValue<string>("BtcCode")) || ((x.Name + "Id") == y.GetTypedColumnValue<string>("BtcCode"))).Count() == 0);

				foreach (var column in newColumns)
				{
					var newColumnsEntity = BtcEntityHelperBase.CreateEntity("BtcIntegrationMappingBPMColumn", UserConnection);
					newColumnsEntity.SetColumnValue("Name", column.Caption);
					var btcCode = column.Name;
					if (column.DataValueType.ValueType == typeof(Guid) && btcCode != "Id")
					{
						btcCode += "Id";
					}
					newColumnsEntity.SetColumnValue("BtcCode", btcCode);
					newColumnsEntity.SetColumnValue("BtcIntegrationMappingBPMEntityId", bpmEntity.GetTypedColumnValue<Guid>("Id"));
					newColumnsEntity.Save(false);
				}

			}
		}

/*		public static void FillIntegrationMappingColumns(Guid UserConnection UserConnection)
		{
			var bpmEntities = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingBPMEntity", null, UserConnection);

			foreach (var bpmEntity in bpmEntities)
			{
				var code = bpmEntity.GetTypedColumnValue<string>("BtcCode");

				var tmpEntity = BtcEntityHelperBase.CreateEntity(code, UserConnection);

				var columns = tmpEntity.Schema.Columns;

				var currBpmColumnEntities = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingBPMColumn", new Dictionary<string, object> { { "BtcIntegrationMappingBPMEntity", bpmEntity.GetTypedColumnValue<Guid>("Id") } }, UserConnection);

				var newColumns = columns.Where(x => currBpmColumnEntities.Where(y => x.Name == y.GetTypedColumnValue<string>("BtcCode")).Count() == 0);

				foreach (var column in newColumns)
				{
					var newColumnsEntity = BtcEntityHelperBase.CreateEntity("BtcIntegrationMappingBPMColumn", UserConnection);
					newColumnsEntity.SetColumnValue("Name", column.Caption);
					newColumnsEntity.SetColumnValue("BtcCode", column.Name);
					newColumnsEntity.SetColumnValue("BtcIntegrationMappingBPMEntityId", bpmEntity.GetTypedColumnValue<Guid>("Id"));
					newColumnsEntity.Save(false);
				}

			}
		}
*/	}
}