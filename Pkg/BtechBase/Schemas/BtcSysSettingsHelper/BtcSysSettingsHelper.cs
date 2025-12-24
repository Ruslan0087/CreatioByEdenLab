using System;
using System.Collections.Generic;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Btech.Base.Entities;

namespace Btech
{
	public static class BtcSysSettingsHelper
	{
		static public readonly Guid SysAdminUnitId = new Guid("A29A3BA5-4B0D-DE11-9A51-005056C00008"); // Все сотрудники компании

		static public readonly Dictionary<string, string> ValueTypeNameColumnMapping = new Dictionary<string, string>
		{
			{ "LongText",       "TextValue" },
			{ "MaxSizeText",    "TextValue" },
			{ "SecureText",     "TextValue" },
			{ "ShortText",      "TextValue" },
			{ "Text",           "TextValue" },
			{ "MediumText",     "TextValue" },
			{ "Integer",        "IntegerValue" },
			{ "Float",          "FloatValue" },
			{ "Boolean",        "BooleanValue" },
			{ "DateTime",       "DateTimeValue" },
			{ "Lookup",         "GuidValue" },
			{ "Binary",         "BinaryValue" }
		};

		public static void SetSysSettingsValue(string code, object value, UserConnection UserConnection)
		{
			var valueTypeName = "";
			//Btech.Base.Log.BtcLogHelperBase.AddRecordLog("SetSysSettingsValueIn", code + "/" + value, UserConnection);
			var eSysSettingsValue = GetSysSettingsCollection(code, ref valueTypeName, UserConnection);
			if (valueTypeName == "SecureText")
			{
				Terrasoft.Core.Configuration.SysSettings.SetValue(UserConnection, code, value);
				return;
			}
			//Btech.Base.Log.BtcLogHelperBase.AddRecordLog("eSysSettingsValue", eSysSettingsValue.Count, UserConnection);
			if (eSysSettingsValue.Count > 0)
			{
				var eSysSettingValue = eSysSettingsValue[0];
				eSysSettingValue.UseAdminRights = false;

				eSysSettingValue.SetColumnValue(ValueTypeNameColumnMapping[valueTypeName], value);
				eSysSettingValue.Save(false);
			}
			else
			{
				throw new Exception("SysSettingsValue not found for SysSettings: " + code);
			}
		}

		public static T GetSysSettingsValue<T>(string code, UserConnection UserConnection)
		{
			var valueTypeName = "";
			var eSysSettingsValue = GetSysSettingsCollection(code, ref valueTypeName, UserConnection);
			if (valueTypeName == "SecureText") return (T)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, code);
			Entity eSysSettingValue;
			if (eSysSettingsValue.Count > 0)
			{
				eSysSettingValue = eSysSettingsValue[0];
				eSysSettingValue.UseAdminRights = false;
			}
			else
			{
				throw new Exception("No system setting value exists");
			}

			return eSysSettingValue.GetTypedColumnValue<T>(ValueTypeNameColumnMapping[valueTypeName]); ;
		}

		public static EntityCollection GetSysSettingsCollection(string code, ref string valueTypeName, UserConnection UserConnection)
		{
			//Btech.Base.Log.BtcLogHelperBase.AddRecordLog("GetSysSettingsCollectionIn", code, UserConnection);
			var sysSettingsEntity = BtcEntityHelperBase.GetEntity("SysSettings", "Code", code, UserConnection);

			if (sysSettingsEntity == null)
			{
				throw new ArgumentException("System setting with given code doesn't exist.", code);
			}

			sysSettingsEntity.UseAdminRights = false;

			valueTypeName = sysSettingsEntity.GetTypedColumnValue<string>("ValueTypeName");
			if (!ValueTypeNameColumnMapping.ContainsKey(valueTypeName))
			{
				throw new Exception("Invalid system setting value type");
			}

			var sysSettingId = sysSettingsEntity.GetTypedColumnValue<Guid>("Id");
			//Btech.Base.Log.BtcLogHelperBase.AddRecordLog("GetSysSettingsCollection1", code + "/" + sysSettingId, UserConnection);
			var filters = new Dictionary<string, object>()
			{
				{"SysSettings", sysSettingId},
				{"IsDef", true}
			};

			var sysSettingsValueEntityCollection = BtcEntityHelperBase.GetEntities("SysSettingsValue", filters, UserConnection);
			//Btech.Base.Log.BtcLogHelperBase.AddRecordLog("sysSettingsValueEntityCollection1", sysSettingsValueEntityCollection.Count, UserConnection);
			if (sysSettingsValueEntityCollection.Count == 0)
			{
				//Btech.Base.Log.BtcLogHelperBase.AddRecordLog("GetSysSettingsCollection2", code + "/" + sysSettingId + "/" + SysAdminUnitId, UserConnection);
				sysSettingsValueEntityCollection = BtcEntityHelperBase.GetEntities("SysSettingsValue", new Dictionary<string, object>() { { "SysSettings", sysSettingId }, { "SysAdminUnit", SysAdminUnitId } }, UserConnection);
				if (sysSettingsValueEntityCollection.Count == 0) throw new Exception("No default system setting value found");
				var sysSettingsValueEntity = sysSettingsValueEntityCollection[0];
				//Btech.Base.Log.BtcLogHelperBase.AddRecordLog("sysSettingsValueEntity", sysSettingsValueEntity.PrimaryColumnValue + "/" + sysSettingsValueEntity.GetColumnValue("GuidValue"), UserConnection);
				sysSettingsValueEntity.SetColumnValue("IsDef", true);
				sysSettingsValueEntity.Save(false);
			}
			//Btech.Base.Log.BtcLogHelperBase.AddRecordLog("GetSysSettingsCollectionOut", sysSettingsValueEntityCollection.Count, UserConnection);
			return sysSettingsValueEntityCollection;
		}

		public static bool SysSettingExists(string code, UserConnection UserConnection)
		{
			return BtcEntityHelperBase.GetEntity("SysSettings", "Code", code, UserConnection) != null;
		}
	}
}
