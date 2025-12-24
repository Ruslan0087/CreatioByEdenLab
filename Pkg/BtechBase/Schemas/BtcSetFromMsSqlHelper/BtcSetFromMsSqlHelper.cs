using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Process;
using Terrasoft.Core.Process.Configuration;

using System.Data.SqlClient;
using Btech;
using System.Globalization;

namespace Btech.MsSql
{
	public interface IShapingMapingMsSql
	{
		Dictionary<string, ShapingMapingConfigMsSql> GetMapingShaping(string Table);
		int ShapingRecord(SqlConnection Conn, Dictionary<string, object> Config, Dictionary<string, ShapingMapingConfigMsSql> MainObj, UserConnection UserConnection = null);
	}


	public class ShapingMapingConfigMsSql
	{
		public string NameBPM { get; set; }
		public string NameMsSql { get; set; }
		public string Type { get; set; }
		public string Value { get; set; }
	}

	public class BtcSetFromMsSqlHelper : IShapingMapingMsSql
	{
		public Dictionary<string, ShapingMapingConfigMsSql> GetMapingShaping(string Table)
		{
			string TableName = "Mapping" + Table;
			Dictionary<string, ShapingMapingConfigMsSql> Map = new Dictionary<string, ShapingMapingConfigMsSql>();

			Type type = typeof(BtcSetFromMsSqlHelper);
			object o = Activator.CreateInstance(type);
			//MethodInfo info = type.GetMethod(Table);
			MethodInfo info = type.GetMethod(TableName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static);
			info.Invoke(o, new object[] { Map });
			return Map;
		}

		private static void MappingContact(Dictionary<string, ShapingMapingConfigMsSql> obj)
		{
			obj.Add("Name", new ShapingMapingConfigMsSql() { NameBPM = "Name", NameMsSql = "PatientName", Type = "String" });
			obj.Add("BirthDate", new ShapingMapingConfigMsSql() { NameBPM = "BirthDate", NameMsSql = "PatientBirthDate", Type = "String" });
			obj.Add("Gender", new ShapingMapingConfigMsSql() { NameBPM = "Gender", NameMsSql = "PatientSexRef", Type = "String" });
			obj.Add("Email", new ShapingMapingConfigMsSql() { NameBPM = "Email", NameMsSql = "PatientEmail", Type = "String" });
			obj.Add("MobilePhone", new ShapingMapingConfigMsSql() { NameBPM = "MobilePhone", NameMsSql = "PatientPhone", Type = "String" });
			obj.Add("BtcPersonalNumber", new ShapingMapingConfigMsSql() { NameBPM = "BtcPersonalNumber", NameMsSql = "PatientPersonalNumber", Type = "String" });
			obj.Add("BtcDrEliksID", new ShapingMapingConfigMsSql() { NameBPM = "BtcDrEliksID", NameMsSql = "PatientID", Type = "String" });
			obj.Add("VIP", new ShapingMapingConfigMsSql() { NameBPM = "VIP", NameMsSql = "PatientIsVIP", Type = "String" });
			obj.Add("PatientHasACL", new ShapingMapingConfigMsSql() { NameBPM = "PatientHasACL", NameMsSql = "PatientHasACL", Type = "String" });
		}

		public int DeleteRecord(SqlConnection Conn, string Table, Dictionary<string, object> DeleteFilters, UserConnection UserConnection = null)
		{
			if (DeleteFilters == null) throw new ArgumentNullException(nameof (DeleteFilters));
			if (DeleteFilters.Count > 0)
			{
				string Where = "";
				foreach (var item in DeleteFilters)
				{
					if ((item.Value != null) && (!string.IsNullOrEmpty(item.Value.ToString())))
					{
						Where = Where + item.Key + " = " + "@" + item.Key + " and ";
					}
				}

				Where = Where.Substring(0, Where.Length - 4);

				string query = "delete from " + Table + " Where " + Where + " ;";
				using (SqlCommand command = new SqlCommand(query, Conn))
				{
					foreach (var item in DeleteFilters)
					{
						if ((item.Value != null) && (!string.IsNullOrEmpty(item.Value.ToString())))
						{
							command.Parameters.AddWithValue("@" + item.Key, item.Value);
						}
					}

					int deleted = command.ExecuteNonQuery();
					return deleted;
				}
			}
			else
			{
				return -1;
			}
		}

		public int ShapingRecord(SqlConnection Conn, Dictionary<string, object> Config, Dictionary<string, ShapingMapingConfigMsSql> MainObj, UserConnection UserConnection = null)
		{
			if (Config == null) throw new ArgumentNullException(nameof(Config));
			if (MainObj == null) throw new ArgumentNullException(nameof(MainObj));
			Dictionary<string, object> ForUpdate = (Dictionary<string, object>)Config["ForUpdate"];
			if (ForUpdate.Count > 0)
			{
				string value = "";
				foreach (var item in MainObj)
				{
					if ((item.Value.Value != null) && (!string.IsNullOrEmpty(item.Value.Value.ToString(CultureInfo.InvariantCulture))))
					{
						value = value + item.Value.NameMsSql + " = " + "@" + item.Value.NameMsSql + ", ";
					}
				}

				string Where = "";
				foreach (var item in ForUpdate)
				{
					if ((item.Value != null) && (!string.IsNullOrEmpty(item.Value.ToString())))
					{
						Where = Where + item.Key + " = " + "@" + item.Key + " and ";
					}
				}

				value = value.Substring(0, value.Length - 2);
				Where = Where.Substring(0, Where.Length - 4);

				string query = "Update " + Config["Table"] + " set " + value + " Where " + Where + " ;";
				using (SqlCommand command = new SqlCommand(query, Conn))
				{
					foreach (var item in MainObj)
					{
						if ((item.Value.Value != null) && (!string.IsNullOrEmpty(item.Value.Value.ToString(CultureInfo.InvariantCulture))))
						{
							command.Parameters.AddWithValue("@" + item.Value.NameMsSql, item.Value.Value);
						}
					}
					foreach (var item in ForUpdate)
					{
						if ((item.Value != null) && (!string.IsNullOrEmpty(item.Value.ToString())))
						{
							command.Parameters.AddWithValue("@" + item.Key, item.Value);
						}
					}
					command.ExecuteNonQuery();
					return 0;
				}
			}
			else
			{
				string value = "";
				string param = "";
				foreach (var item in MainObj)
				{
					if (!string.IsNullOrEmpty(item.Value.Value))
					{

						value = value + item.Value.NameMsSql + ", ";
						param = param + "@" + item.Value.NameMsSql + ", ";
					}
				}

				param = param.Substring(0, param.Length - 2);
				value = value.Substring(0, value.Length - 2);
				string query = "INSERT INTO " + Config["Table"] + " (" + value + ") VALUES (" + param +
							   ") ; SELECT SCOPE_IDENTITY() AS id;";
				using (SqlCommand command = new SqlCommand(query, Conn))
				{
					foreach (var item in MainObj)
					{
						if ((item.Value.Value != null) && (!string.IsNullOrEmpty(item.Value.Value.ToString(CultureInfo.InvariantCulture))))
						{
							command.Parameters.AddWithValue("@" + item.Value.NameMsSql, item.Value.Value);
						}
					}

					int lastId = Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
					return lastId;
				}
			}
		}
	}
}
