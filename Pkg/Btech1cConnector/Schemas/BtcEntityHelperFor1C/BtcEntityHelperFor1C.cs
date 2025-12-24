using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Process;
using Terrasoft.Core.Process.Configuration;

using Newtonsoft;
using System.IO;
using Btech.Base.Log;
using System.Reflection;


namespace Btech
{
	public class BtcEntityHelperFor1C
	{
		
		public static string AddRecordFrom1CDictonary(MapingConfig Config, JToken jToken, UserConnection UserConnection)
		{
			string res = "";
			string jsonBPM = "";
			string GuidDic = "";
		//	try
		//	{
				Dictionary<string, string> ForDic = new Dictionary<string, string>();
				Dictionary<string, string> Lookup = new Dictionary<string, string>();

				Dictionary<string, string> ValueForEntity = new Dictionary<string, string>();
				foreach (var key in Config.MapFor1C.Keys)
				{

					if (Config.MapForDic.ContainsKey(Config.MapFor1C[key]))
					{
						if (jToken[key] != null && jToken[key].ToString() != "")
						{
							if (jToken[key].ToString() != "")
							{
								ForDic.Clear();
								var entSchem = ((EntitySchemaManager)UserConnection.GetSchemaManager("EntitySchemaManager")).FindInstanceByName(Config.MapForDic[Config.MapFor1C[key]]);
								string DisplayColumn = entSchem.PrimaryDisplayColumn.Name;								
								ForDic.Add(DisplayColumn, "");
								ForDic.Add("BtcGuid1C", jToken[key].ToString());
								GuidDic = FindRecordOrCreateDic(Config.MapForDic[Config.MapFor1C[key]], "BtcGuid1C", ForDic, UserConnection);
								ValueForEntity.Add(Config.MapFor1C[key], GuidDic);
							}
						}
					}
					else
					{
						if (jToken[key] != null)
						{
							ValueForEntity.Add(Config.MapFor1C[key], jToken[key].ToString());
						}
					}
				}

				foreach (var key in Config.DefaultValueDic.Keys)
				{
					ValueForEntity.Add(key, Config.DefaultValueDic[key].ToString());
				}
				jsonBPM = JsonConvert.SerializeObject(ValueForEntity, Formatting.Indented);

				string Record = CreateOrUpdateRecord(Config.TableBPM, Config.SearchField, ValueForEntity, UserConnection);

				if (Config.TabDic != null)
				{
					foreach (var key in Config.TabDic.Keys)
					{
						var ArrayDetail = jToken[key].AsJEnumerable().ToArray();
						DeleteDetail(Config.TabDic[key]["Main"]["Table"],Config.TabDic[key]["MapFor1C"]["Ссылка"],Record, UserConnection);
						foreach (var itemDet in ArrayDetail)
						{
							AddRecordDetailFrom1CDictonary(Config, itemDet, key, UserConnection);
						}
					}
				}

				res = Record;
				if (Config.Macros.Count != 0)
                {
                    foreach (var element in Config.Macros)
                    {
                        Type Class = Type.GetType(element.Key);
                        Activator.CreateInstance(Class);
                        MethodInfo info = Class.GetMethod(element.Value, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
                        var q = info.Invoke(Class, new object[] { Config, jToken, Record });
                    }
                }
		//	}
		//	catch (Exception ex)
		//	{
		//		BtcLogHelper.AddRecordLogEx("Error__AddRecordFrom1CDictonary  " + Config.TableBPM, ex, UserConnection);		
		//		res = ex.Message + " jsonBPM " + jsonBPM + "GuidDic " + GuidDic + " StackTrace " + ex.StackTrace;
		//	}
			return res;
		}

		private static void AddRecordDetailFrom1CDictonary(MapingConfig Config, JToken jToken, string key, UserConnection UserConnection)
		{
			var ConfigDetail = new MapingConfig();
			ConfigDetail.TableBPM = Config.TabDic[key]["Main"]["Table"];

			ConfigDetail.MapFor1C = Config.TabDic[key]["MapFor1C"];
			ConfigDetail.MapForDic = Config.TabDic[key]["MapForDic"];
			ConfigDetail.DefaultValueDic = Config.TabDic[key]["DefaultValueDic"];
			//ConfigDetail.TabDic = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>();
			AddRecordFrom1CDictonary(ConfigDetail, jToken, UserConnection);
		}

		public static void DeleteDetail(string Table, string Field, string Record, UserConnection UserConnection)
		{
			var delete = new Delete(UserConnection)
				.From(Table)
				.Where(Field).IsEqual(Column.Parameter(Record));
			delete.BuildParametersAsValue = true;
			using (var dbExecutor = UserConnection.EnsureDBConnection())
			{
				try
				{
					dbExecutor.StartTransaction();
					delete.Execute(dbExecutor);
					dbExecutor.CommitTransaction();

				}
				catch (Exception ex)
				{
					dbExecutor.RollbackTransaction();
				}
			}
		}

		public static Entity CreateEntity(string entityName, UserConnection UserConnection)
		{
			var schema = UserConnection.EntitySchemaManager.GetInstanceByName(entityName);
			var entity = schema.CreateEntity(UserConnection);
			entity.SetDefColumnValues();
			return entity;
		}

		public static Entity GetEntity(string entityName, Guid id, UserConnection UserConnection)
		{
			var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
			esq.AddAllSchemaColumns(); //Додати всі стовпці
			var entity = esq.GetEntity(UserConnection, id);
			return entity;
		}

		public static Entity GetEntity(string entityName, string primaryColumnName, object primaryColumnValue, UserConnection UserConnection)
		{
			var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
			esq.AddAllSchemaColumns(); //Додати всі стовпці

			var filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, primaryColumnName, primaryColumnValue);
			esq.Filters.Add(filter);

			var entities = esq.GetEntityCollection(UserConnection);
			Entity entity = null;
			if (entities.Count > 0)
			{
				entity = entities[0];
			}

			return entity;
		}

		public static EntityCollection GetEntities(string entityName, Dictionary<string, object> filters, List<string> columns, UserConnection UserConnection)
		{
			var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
			esq.AddAllSchemaColumns(); //Додати всі стовпці

			foreach (var column in columns)
			{
				esq.AddColumn(column);
			}

			if (filters != null)
			{
				foreach (var item in filters)
				{
					if (item.Value.GetType() == typeof(object[]))
					{
						var filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, (object[])item.Value);
						esq.Filters.Add(filter);
					}
					else
					{
						var filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, item.Value);
						esq.Filters.Add(filter);
					}
				}
			}

			var entities = esq.GetEntityCollection(UserConnection);

			return entities;
		}

		public static EntityCollection GetEntities(string entityName, Dictionary<string, object> filters, UserConnection UserConnection)
		{
			var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
			esq.AddAllSchemaColumns(); //Додати всі стовпці

			if (filters != null)
			{
				foreach (var item in filters)
				{
					if (item.Value.GetType() == typeof(object[]))
					{
						var filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, (object[])item.Value);
						esq.Filters.Add(filter);
					}
					else
					{
						var filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, item.Value);
						esq.Filters.Add(filter);
					}
				}
			}

			var entities = esq.GetEntityCollection(UserConnection);

			return entities;
		}

		/*		
		public static string AddRecordEntity(string entityName, Dictionary<string, object> values, UserConnection UserConnection)
		{
			string res = "";
			try
			{
				EntitySchema schemaWrite = UserConnection.EntitySchemaManager.GetInstanceByName(entityName);
				Entity entity = schemaWrite.CreateEntity(UserConnection);
		
				if (values != null)
				{
					entity.SetDefColumnValues();
					foreach (var item in values)
					{
						if (item.Value.GetType() == typeof(object[]))
						{
							entity.SetColumnValue(item.Key, (object[])item.Value);
						}
						else
						{
							entity.SetColumnValue(item.Key, item.Value);
						}
					}
				}
				entity.Save();
				res = "successfully";
			}
			catch (Exception ex)
			{
				res = ex.Message;
			}
			return res;
		}
		*/
		public static string CreateOrUpdateRecord(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection)
		{
			Entity SchemaEntity = null;
			if (row.ContainsKey(FieldFromSearch))
			{
				var SearchField = row[FieldFromSearch];
				SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);
			}
			string guid = Guid.NewGuid().ToString();
			if (SchemaEntity == null)
			{
				SchemaEntity = CreateEntity(Table, UserConnection);
				SchemaEntity.SetColumnValue("Id", Guid.Parse(guid));
			}
			SetDictionaryToEntity(row, SchemaEntity, Table, UserConnection);
			guid = SchemaEntity.GetTypedColumnValue<Guid>("Id").ToString();
			SchemaEntity.Save(false);
			return guid;
		}

		//Создаем запись в справочнике или находим ее
		public static string FindRecordOrCreateDic(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection)
		{
			var SearchField = row[FieldFromSearch];
			string guid = Guid.NewGuid().ToString();
			bool flag = false;
			if (SearchField != null && SearchField.ToString() != "")
			{
				var SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);

				if (SchemaEntity == null)
				{
					flag = true;
					SchemaEntity = CreateEntity(Table, UserConnection);
					SchemaEntity.SetColumnValue("Id", Guid.Parse(guid));
				}
				SetLookupValueToEntity(row, SchemaEntity, Table, UserConnection);
				guid = SchemaEntity.GetTypedColumnValue<Guid>("Id").ToString();
				if (flag)
				{
					SchemaEntity.Save(false);
				}

			}
			return guid;
		}

		public static object ConvertTypeValue(string Table, string Field, string value, UserConnection UserConnection)
		{
			EntitySchema schema = UserConnection.EntitySchemaManager.FindInstanceByName(Table);
			Type Typ = schema.Columns.GetByColumnValueName(Field).DataValueType.ValueType;
			if (schema == null) {
				return value;
			}
			if (Typ == null) {
				return value;
			}
			if (Typ == typeof(Boolean))
            {
                bool bo = false;
                if ((value == "true") || (value == "Истина") || (value == "Да"))
                {
                    bo = true;
                }
                if ((value == "false") || (value == "Ложь") || (value == "Нет"))
                {
                    bo = false;
                }
                return bo;
            }
			if (Typ == typeof(Int32))
			{
				int intValue;
				if (Int32.TryParse(value, out intValue))
				{
					return intValue;
				}
			}
			if (Typ == typeof(decimal))
			{
				decimal decimalValue;
				if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CreateSpecificCulture("en-US"), out decimalValue))
				{
					return decimalValue;
				}
				else if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CreateSpecificCulture("ru-RU"), out decimalValue))
				{
					return decimalValue;
				}
			}
			if (Typ == typeof(string))
			{
				if (!string.IsNullOrEmpty(value))
				{
					var textDataValueType = (TextDataValueType)
							schema.Columns.GetByColumnValueName(Field).DataValueType;
					int size = textDataValueType.Size;
					if (!textDataValueType.IsMaxSize && (value.Length > size))
					{
						value = value.Substring(0, size);
					}
					return value;
				}
			}
			if (Typ == typeof(DateTime))
			{
				return DateTime.Parse(value);
			}
			if (Typ == typeof(Guid))
			{
				Guid GuidValue;
				if (Guid.TryParse(value, out GuidValue))
				{
					return GuidValue;
				}
			}
			return value;
		}

		//Создаем запись в справочнике
		public static void SetLookupValueToEntity(Dictionary<string, string> data, Entity entity, string Table, UserConnection UserConnection)
		{
			Dictionary<string, string> Lookup = new Dictionary<string, string>();
			//BtcMappingForBPM.LookupMapping(Lookup);
			var entSchem = ((EntitySchemaManager)UserConnection.GetSchemaManager("EntitySchemaManager")).FindInstanceByName(Table);
			string NameLookup = entSchem.PrimaryDisplayColumn.Name;  
			foreach (var row in data)
			{
				decimal resD = 0;
				if (row.Key == NameLookup && row.Value == "")
				{
					entity.SetColumnValue(row.Key, "Не заполнено");
				}
				else
				{
					entity.SetColumnValue(row.Key, ConvertTypeValue(Table, row.Key, row.Value, UserConnection));
				}
			}
		}

		public static void SetDictionaryToEntity(Dictionary<string, string> data, Entity entity, string Table, UserConnection UserConnection)
		{
			foreach (var row in data)
			{
				decimal resD = 0;
				if (row.Value != null || row.Value != "")
				{
					if (row.Value == "")
					{
						entity.SetColumnValue(row.Key, "Не заполнено");
					}
					else
					{	
						object value = ConvertTypeValue(Table, row.Key, row.Value, UserConnection);
						entity.SetColumnValue(row.Key, value);
					}
				}
			}
		}

		public static string FindRecordFromGuid1C(string Table, string FieldFromSearch, string ValueFromSearch, UserConnection UserConnection)
		{
			var SearchField = ValueFromSearch;
			string guid = "";
			if (SearchField != null && SearchField.ToString() != "")
			{
				var SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);
				guid = SchemaEntity.GetTypedColumnValue<string>("BtcGuid1C");

			}
			return guid;
		}
		public static string FindRecordFromId(string Table, string FieldFromSearch, string ValueFromSearch, UserConnection UserConnection)
		{
			var SearchField = ValueFromSearch;
			string guid = "";
			if (SearchField != null && SearchField.ToString() != "")
			{
				var SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);
				guid = SchemaEntity.GetTypedColumnValue<string>("Id");

			}
			return guid;
		}

		public static string FindValueRecord(string Table, string FieldFromSearch, string ValueFromSearch, string ReturnValue, UserConnection UserConnection)
		{
			var SearchField = ValueFromSearch;
			string res = "";
			if (SearchField != null && SearchField.ToString() != "")
			{
				var SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);
				res = SchemaEntity.GetColumnValue(ReturnValue).ToString();

			}
			return res;
		}
		
	}
}
