//Created by IlWat
//V. 1.0.0:002

using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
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
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq;

namespace Btech.Base.Entities
{

    public static class BtcEntityHelperBase
    {
        public static Entity GetOrCreateEntity(string entityName, Dictionary<string, object> filters, UserConnection UserConnection)
        {
            var entity = GetEntity(entityName, filters, UserConnection);

            if (entity == null)
                entity = CreateEntity(entityName, UserConnection);
            return entity;
        }
        public static Entity CreateEntity(string entityName, UserConnection UserConnection)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            var schema = UserConnection.EntitySchemaManager.GetInstanceByName(entityName);
            var entity = schema.CreateEntity(UserConnection);
            entity.SetDefColumnValues();
            return entity;
        }
        public static Entity CopyEntity(Entity entityToCopy, string entitySchemaName, UserConnection UserConnection)
        {
            var columns = entityToCopy.GetColumnValueNames();
            var newEntity = Btech.Base.Entities.BtcEntityHelperBase.CreateEntity(entitySchemaName, UserConnection);
            foreach (string column in columns)
            {
                if (column == "Id" || column == "CreatedById" || column == "CreatedOn" || column == "ModifiedById" || column == "ModifiedOn" || column == "ProcessListeners") continue;
                newEntity.SetColumnValue(column, entityToCopy.GetColumnValue(column));
            }
            newEntity.Save(false);
            return newEntity;
        }
        public static Entity GetEntity(string entityName, Guid id, UserConnection UserConnection, bool useAdminRights = false)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            esq.UseAdminRights = useAdminRights;

            var entity = esq.GetEntity(UserConnection, id);
            return entity;
        }
        //Added optionalness of AddAllSchemaColumns // 20.11.2019 by Illgeo
        public static Entity GetEntity(string entityName, Guid id, List<string> columns, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            foreach (var column in columns)
            {
                esq.AddColumn(column);
            }
            if (!addAllSchemaColumns)
            {
                var esqColumns = esq.Columns.ToArray();
                for (int i = esqColumns.Count() - 1; i >= 0; i--)
                {
                    var column = esqColumns[i];
                    if (!columns.Contains(column.Path) && column.Path != "Id")
                    {
                        esq.RemoveColumn(column.Path);
                    }
                }
            }
            esq.UseAdminRights = useAdminRights;
            var entity = esq.GetEntity(UserConnection, id);
            return entity;
        }

        public static EntityCollection GetEntities(string entityName, Dictionary<string, object> filters,
                List<string> columns, int pageNumber, int pageSize, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            esq.UseAdminRights = useAdminRights;
            var idColumn = esq.AddColumn("Id"); //РґРѕР±Р°РІР»СЏРµРј РєРѕР»РѕРЅРєСѓ РІ Р·Р°РїСЂРѕСЃ Рё РѕРґРЅРѕРІСЂРµРјРµРЅРЅРѕ РїРѕР»СѓС‡Р°РµРј РµРµ СЌРєР·РµРјРїР»СЏСЂ
            idColumn.OrderDirection = OrderDirection.Ascending;
            idColumn.OrderPosition = 1;
            esq.RowCount = (pageNumber * pageSize) + pageSize;  //РљС–Р»СЊРєС–СЃС‚СЊ Р·Р°РїРёСЃС–РІ РІ Р·Р°РїРёС‚С–
            esq.SkipRowCount = (pageNumber * pageSize);  // РЎРєС–Р»СЊРєРё Р·Р°РїРёСЃС–РІ РїРѕС‚СЂС–Р±РЅРѕ РїСЂРѕРїСѓСЃС‚РёС‚Рё
            foreach (var column in columns)
            {
                esq.AddColumn(column);
            }
            if (!addAllSchemaColumns)
            {
                var esqColumns = esq.Columns.ToArray();
                for (int i = esqColumns.Count() - 1; i >= 0; i--)
                {
                    var column = esqColumns[i];
                    if (!columns.Contains(column.Path) && column.Path != "Id")
                    {
                        esq.RemoveColumn(column.Path);
                    }
                }
            }
            //Changed_30.07.2019
            SetFilters(esq.Filters, filters, esq);
            // if (filters != null)
            // {
            // 	foreach (var item in filters)
            // 	{
            // 		if (item.Value.GetType() == typeof(RightFilterOperand))
            // 		{
            // 			var rightOperation = (RightFilterOperand)item.Value;
            // 			var filter = 	esq.CreateFilterWithParameters(rightOperation.ComparisonType, item.Key, rightOperation.Value);
            // 							esq.Filters.Add(filter);
            // 		}
            // 		else if (item.Value.GetType() == typeof(object[]))
            // 		{
            // 			var filter = 	esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, (object[])item.Value);
            // 							esq.Filters.Add(filter);
            // 		}
            // 		else
            // 		{
            // 			var filter = 	esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, item.Value);
            // 							esq.Filters.Add(filter);
            // 		}
            // 	}
            // }
            //EndChanged_30.07.2019
            var entities = esq.GetEntityCollection(UserConnection);

            return entities;
        }
        //
        public static void SetFilters(EntitySchemaQueryFilterCollection filterGroup, Dictionary<string, object> dFilter, EntitySchemaQuery esq)
        {
            //EntitySchemaQueryFilterCollection res = new EntitySchemaQueryFilterCollection(esq);
            if (filterGroup == null) throw new ArgumentNullException(nameof(filterGroup));
            if (esq == null) throw new ArgumentNullException(nameof(esq));
            if (dFilter != null)
            {
                foreach (var item in dFilter)
                {
                    if (item.Value == null)
                    {
                        var filter = esq.CreateIsNullFilter(item.Key);
                        filterGroup.Add(filter);
                    }
                    else if (item.Value.GetType() == typeof(RightFilterOperandIsNotNull))
                    {
                        var filter = esq.CreateIsNotNullFilter(item.Key);
                        filterGroup.Add(filter);
                    }
                    else if (item.Value.GetType() == typeof(RightGroupFilterOperand))
                    {
                        var currGroupFilters = (RightGroupFilterOperand)item.Value;
                        var currFilterCollections = new EntitySchemaQueryFilterCollection(esq)
                        {
                            LogicalOperation = currGroupFilters.LogicalOperation
                        };
                        SetFilters(currFilterCollections, currGroupFilters.Filters, esq);
                        filterGroup.Add(currFilterCollections);
                    }
                    else if (item.Value.GetType() == typeof(RightFilterOperand[]))
                    {
                        var currValues = (RightFilterOperand[])item.Value;

                        foreach (var currV in currValues)
                        {
                            var filter = esq.CreateFilterWithParameters(currV.ComparisonType, item.Key, currV.Value);
                            filterGroup.Add(filter);
                        }

                    }
                    else if (item.Value.GetType() == typeof(RightFilterOperand))
                    {
                        var rightOperation = (RightFilterOperand)item.Value;
                        //Changed 13.05.2021
                        IEntitySchemaQueryFilterItem filter;
                        if (rightOperation.Value.GetType() == typeof(object[])) filter = esq.CreateFilterWithParameters(rightOperation.ComparisonType, item.Key, (object[])rightOperation.Value);
                        else filter = esq.CreateFilterWithParameters(rightOperation.ComparisonType, item.Key, rightOperation.Value);
                        //Changed 13.05.2021
                        filterGroup.Add(filter);
                    }
                    else if (item.Value.GetType() == typeof(object[]))
                    {
                        var filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, (object[])item.Value);
                        filterGroup.Add(filter);
                    }
                    else
                    {
                        var filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, item.Value);
                        filterGroup.Add(filter);
                    }
                }
            }
        }

        public static EntityCollection GetEntities(string entityName, Dictionary<string, object> filters, List<string> columns, LogicalOperationStrict operation, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            foreach (var column in columns)
            {
                esq.AddColumn(column);
            }
            if (!addAllSchemaColumns)
            {
                var esqColumns = esq.Columns.ToArray();
                for (int i = esqColumns.Count() - 1; i >= 0; i--)
                {
                    var column = esqColumns[i];
                    if (!columns.Contains(column.Path) && column.Path != "Id")
                    {
                        esq.RemoveColumn(column.Path);
                    }
                }
            }
            esq.UseAdminRights = useAdminRights;

            esq.Filters.LogicalOperation = operation;

            //Changed_30.07.2019
            SetFilters(esq.Filters, filters, esq);
            // if (filters != null)
            // {
            // 	foreach (var item in filters)
            // 	{
            // 		if (item.Value.GetType() == typeof(object[]))
            // 		{
            // 			var filter = 	esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, (object[])item.Value);
            // 							esq.Filters.Add(filter);
            // 		}
            // 		else
            // 		{
            // 			var filter = 	esq.CreateFilterWithParameters(FilterComparisonType.Equal, item.Key, item.Value);
            // 							esq.Filters.Add(filter);
            // 		}
            // 	}
            // }

            //EndChanged_30.07.2019

            var entities = esq.GetEntityCollection(UserConnection);

            return entities;
        }


        public static Entity GetEntity(string entityName, string primaryColumnName, object primaryColumnValue, UserConnection UserConnection, bool useAdminRights = false)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            esq.UseAdminRights = useAdminRights;
            esq.RowCount = 1;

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

        public static Entity GetEntity(string entityName, string primaryColumnName, object primaryColumnValue, List<string> columns, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            foreach (var column in columns)
            {
                esq.AddColumn(column);
            }
            if (!addAllSchemaColumns)
            {
                var esqColumns = esq.Columns.ToArray();
                for (int i = esqColumns.Count() - 1; i >= 0; i--)
                {
                    var column = esqColumns[i];
                    if (!columns.Contains(column.Path) && column.Path != "Id")
                    {
                        esq.RemoveColumn(column.Path);
                    }
                }
            }
            esq.UseAdminRights = useAdminRights;

            var filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, primaryColumnName, primaryColumnValue, 1);
            esq.Filters.Add(filter);

            var entities = esq.GetEntityCollection(UserConnection);
            Entity entity = null;
            if (entities.Count > 0)
            {
                entity = entities[0];
            }

            return entity;
        }
        public static Entity GetEntity(string entityName, Dictionary<string, object> filters, UserConnection UserConnection)
        {
            Entity res = null;

            var entities = GetEntities(entityName, filters, UserConnection);
            if (entities.Count > 0)
                res = entities[0];

            return res;
        }
        public static Entity GetLastEntity(string entityName, Dictionary<string, object> filters, UserConnection UserConnection)
        {
            Entity res = null;
            var createdOnOrderedColumnOperand = new ColumnOperand()
            {
                ColumnName = "CreatedOn",
                OrderDirection = Terrasoft.Common.OrderDirection.Descending,
                OrderPosition = 0
            };
            var entities = GetEntities(entityName, filters, new ColumnOperand[] { createdOnOrderedColumnOperand }, UserConnection, false, true, 1);
            if (entities.Count > 0)
                res = entities[0];

            return res;
        }
		public static Entity GetLastEntity(string entityName, Dictionary<string, object> filters, List<string> columns,UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true)
		{
			Entity res = null;
			var createdOnOrderedColumnOperand = new ColumnOperand()
			{
				ColumnName = "CreatedOn",
				OrderDirection = Terrasoft.Common.OrderDirection.Descending,
				OrderPosition = 0
			};
			var entities = GetEntities(entityName, filters, columns, new ColumnOperand[] { createdOnOrderedColumnOperand }, UserConnection, useAdminRights, addAllSchemaColumns, 1);
			if (entities.Count > 0)
				res = entities[0];

			return res;
		}
        public static Entity GetEntity(string entityName, Dictionary<string, object> filters, List<string> columns, UserConnection UserConnection)
        {
            Entity res = null;

            var entities = GetEntities(entityName, filters, columns, UserConnection);
            if (entities.Count > 0)
                res = entities[0];

            return res;
        }
        public static EntityCollection GetEntities(string entityName, Dictionary<string, object> filters, UserConnection UserConnection, bool useAdminRights = false)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            esq.UseAdminRights = useAdminRights;

            //Changed_30.07.2019

            SetFilters(esq.Filters, filters, esq);

            //EndChanged_30.07.2019

            var entities = esq.GetEntityCollection(UserConnection);

            return entities;
        }

        //By Klymenko Danyil
        public static void SetColumnValueToEntities(string entityName, Dictionary<string, object> filters, string columnName, object columnValue, UserConnection UserConnection, bool useAdminRights = false)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            esq.UseAdminRights = useAdminRights;

            SetFilters(esq.Filters, filters, esq);

            var entities = esq.GetEntityCollection(UserConnection);
            foreach (var entity in entities)
            {
                entity.SetColumnValue(columnName, columnValue);
                entity.Save(false);
            }

        }
        public static void SetColumnValuesToEntities(string entityName, Dictionary<string, object> filters, Dictionary<string, object> columnValues, UserConnection UserConnection, bool useAdminRights = false)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            esq.UseAdminRights = useAdminRights;

            SetFilters(esq.Filters, filters, esq);

            var entities = esq.GetEntityCollection(UserConnection);
            foreach (var entity in entities)
            {
                foreach (var columnValue in columnValues)
                {
                    entity.SetColumnValue(columnValue.Key, columnValue.Value);
                }
                entity.Save(false);
            }
        }
        // end
        public static EntityCollection GetEntities(string entityName, Dictionary<string, object> filters,
            List<string> columns, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true,
            int rowCount = -1)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            if (rowCount > 0)
                esq.RowCount = rowCount;
            foreach (var column in columns)
            {
                esq.AddColumn(column);
            }
            if (!addAllSchemaColumns)
            {
                var esqColumns = esq.Columns.ToArray();
                for (int i = esqColumns.Count() - 1; i >= 0; i--)
                {
                    var column = esqColumns[i];
                    if (!columns.Contains(column.Path) && column.Path != "Id")
                    {
                        esq.RemoveColumn(column.Path);
                    }
                }
            }
            esq.UseAdminRights = useAdminRights;


            //Changed_30.07.2019
            SetFilters(esq.Filters, filters, esq);

            //EndChanged_30.07.2019

            var entities = esq.GetEntityCollection(UserConnection);

            return entities;
        }
        public static EntityCollection GetEntities(string entityName, Dictionary<string, object> filters,
            IEnumerable<ColumnOperand> columns, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true,
            int rowCount = -1)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            if (rowCount > 0)
                esq.RowCount = rowCount;
            foreach (var column in columns)
            {
                var currColumn = esq.AddColumn(column.ColumnName);
                currColumn.OrderDirection = column.OrderDirection;
                currColumn.OrderPosition = column.OrderPosition;
            }
            if (!addAllSchemaColumns)
            {
                var esqColumns = esq.Columns.ToArray();
                for (int i = esqColumns.Count() - 1; i >= 0; i--)
                {
                    var column = esqColumns[i];
                    if (!columns.Any(x => column.Path == x.ColumnName) && column.Path != "Id")
                    {
                        esq.RemoveColumn(column.Path);
                    }
                }
            }
            esq.UseAdminRights = useAdminRights;

            SetFilters(esq.Filters, filters, esq);
            return esq.GetEntityCollection(UserConnection);
        }
        public static EntityCollection GetEntities(string entityName, Dictionary<string, object> filters, List<string> listColumns,
            IEnumerable<ColumnOperand> columns, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true,
            int rowCount = -1)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (listColumns == null) throw new ArgumentNullException(nameof(columns));
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
            esq.AddAllSchemaColumns(); //Р”РѕРґР°С‚Рё РІСЃС– СЃС‚РѕРІРїС†С–
            if (rowCount > 0)
                esq.RowCount = rowCount;
            foreach (var listColumnn in listColumns)
            {
                esq.AddColumn(listColumnn);
            }
            foreach (var column in columns)
            {
                var currColumn = esq.AddColumn(column.ColumnName);
                currColumn.OrderDirection = column.OrderDirection;
                currColumn.OrderPosition = column.OrderPosition;
            }
            if (!addAllSchemaColumns)
            {
                var esqColumns = esq.Columns.ToArray();
                for (int i = esqColumns.Count() - 1; i >= 0; i--)
                {
                    var column = esqColumns[i];
                    if (!listColumns.Contains(column.Path) && !columns.Any(x => column.Path == x.ColumnName) && column.Path != "Id")
                    {
                        esq.RemoveColumn(column.Path);
                    }
                }
            }
            esq.UseAdminRights = useAdminRights;

            SetFilters(esq.Filters, filters, esq);
            return esq.GetEntityCollection(UserConnection);
        }


        //By Mant

        public static void SetLookupValueToEntity(Dictionary<string, string> data, Entity entity, string Table, UserConnection UserConnection, string placeholderName = "-", bool setEmptyValues = false)
        {
            //BtcMappingForBPM.LookupMapping(Lookup);
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            var entSchem = ((EntitySchemaManager)UserConnection.GetSchemaManager("EntitySchemaManager")).FindInstanceByName(Table);
            string NameLookup = entSchem.PrimaryDisplayColumn.Name;
            foreach (var row in data)
            {
                //decimal resD = 0;
                if (row.Key == NameLookup && String.IsNullOrEmpty(row.Value))
                {
                    entity.SetColumnValue(row.Key, "-");
                }
                else
                {
                    //if (!String.IsNullOrWhiteSpace(row.Value))
                    //{
                    object value = ConvertTypeValue(Table, row.Key, row.Value, UserConnection, placeholderName);
                    if (!setEmptyValues && value != null && !string.IsNullOrEmpty(value.ToString()))
                    {
                        entity.SetColumnValue(row.Key, value);
                    }
                    //}
                }
            }
        }

        public static object ConvertTypeValue(string Table, string Field, string value, UserConnection UserConnection, string placeholderName = "-")
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            EntitySchema schema = UserConnection.EntitySchemaManager.FindInstanceByName(Table);
            Type Typ = schema.Columns.GetByColumnValueName(Field).DataValueType.ValueType;
            if (schema == null)
            {
                return value;
            }
            if (Typ == null)
            {
                return value;
            }
            if (value == null)
            {
                return null;
            }
            if (string.IsNullOrEmpty(value) && Typ != typeof(string))
            {
                return null;
            }
            if (Typ == typeof(Boolean))
            {
                bool bo = false;
                if ((value == "true"))
                {
                    bo = true;
                }
                if ((value == "false"))
                {
                    bo = false;
                }
                return bo;
            }
            if (Typ == typeof(Int32))
            {
                if (Int32.TryParse(value, out int intValue))
                {
                    return intValue;
                }
                else
                {
                    return 0;
                }
            }
            if (Typ == typeof(decimal))
            {
                value = value.Replace(",", ".");
                if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CreateSpecificCulture("en-US"), out decimal decimalValue))
                {
                    return decimalValue;
                }
                else if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.CreateSpecificCulture("ru-RU"), out decimalValue))
                {
                    return decimalValue;
                }
                else
                {
                    return 0;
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
                else
                {
                    return placeholderName;
                }
            }
            if (Typ == typeof(DateTime))
            {
                return DateTime.Parse(value);
            }
            if (Typ == typeof(Guid))
            {
                if (Guid.TryParse(value, out Guid GuidValue))
                {
                    return GuidValue;
                }
                return null;
            }
            return value;
        }

        public static string CreateOrUpdateRecord(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection, Action<Entity> beforeCreateLookup = null, Func<string, string, string, Dictionary<string, string>, UserConnection, Entity> lookupCreator = null, string placeholderName = "-")
        {
            return CreateOrUpdateRecordV2(Table, FieldFromSearch, row, UserConnection, null, null, beforeCreateLookup, lookupCreator, placeholderName);
        }

        public static string CreateOrUpdateRecordV2(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection, IBeforeCreateLookupHandler beforeCreateLookupHandler = null, Dictionary<string, object> beforeCreateLookupArguments = null, Action<Entity> beforeCreateLookup = null, Func<string, string, string, Dictionary<string, string>, UserConnection, Entity> lookupCreator = null, string placeholderName = "-", bool dontCreateNewRecord = false, bool setEmptyValues = false)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (row == null) throw new ArgumentNullException(nameof(row));
            //bool log = false;
            //if (Table == "Order") log = true;
            Entity SchemaEntity = null;
            var SearchField = "";
            if (row.ContainsKey(FieldFromSearch))
            {
                SearchField = row[FieldFromSearch];
                SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);
            }
            string guid = Guid.NewGuid().ToString();
            if (SchemaEntity == null)
            {//.
             //if (log) Btech.Base.Log.BtcLogHelperBase.AddRecordLog("lookupCreator", UserConnection);
                SchemaEntity = lookupCreator?.Invoke(SearchField, Table, FieldFromSearch, row, UserConnection);
                //if (log) Btech.Base.Log.BtcLogHelperBase.AddRecordLog("lookupCreator isNull:" + (SchemaEntity == null).ToString(), UserConnection);
            }
            if (SchemaEntity == null)
            {
                //if (log) Btech.Base.Log.BtcLogHelperBase.AddRecordLog("beforeDont", UserConnection);
                if (dontCreateNewRecord) return Guid.Empty.ToString();
                //if (log) Btech.Base.Log.BtcLogHelperBase.AddRecordLog("afterDont", UserConnection);
                SchemaEntity = CreateEntity(Table, UserConnection);
                SchemaEntity.SetColumnValue("Id", Guid.Parse(guid));
                //if (log) Btech.Base.Log.BtcLogHelperBase.AddRecordLog("afterDont isNull:" + (SchemaEntity == null).ToString(), UserConnection);
            }
            var entityChanged = SetDictionaryToEntity(row, SchemaEntity, Table, UserConnection, placeholderName, setEmptyValues);
            //if (log) Btech.Base.Log.BtcLogHelperBase.AddRecordLog("entityChanged", UserConnection);
            //if (log && SchemaEntity != null) Btech.Base.Log.BtcLogHelperBase.AddRecordLog("entityChanged", Entity.SerializeToJson(SchemaEntity), UserConnection);
            guid = SchemaEntity.GetTypedColumnValue<Guid>("Id").ToString();
            if (beforeCreateLookupHandler == null)
            {
                if (BtcSysSettingsHelper.SysSettingExists("BtcBeforeCreateLookupHandler", UserConnection))
                {
                    var handlerName = BtcSysSettingsHelper.GetSysSettingsValue<string>("BtcBeforeCreateLookupHandler", UserConnection);
                    if (!string.IsNullOrWhiteSpace(handlerName))
                    {
                        var customBeforeCreateLookupHandler = Activator.CreateInstance(Type.GetType(handlerName));
                        if (!(customBeforeCreateLookupHandler is IBeforeCreateLookupHandler)) throw new Exception("Invalid class specified in system setting");
                        beforeCreateLookupHandler = customBeforeCreateLookupHandler as IBeforeCreateLookupHandler;
                    }
                }
            }
            if (beforeCreateLookupHandler == null) beforeCreateLookupHandler = new DefaultBeforeCreateLookupHandler();
            if (beforeCreateLookupArguments == null)
            {
                beforeCreateLookupArguments = new Dictionary<string, object> { { "SearchField", FieldFromSearch }, { "SourceMethod", "CreateOrUpdateRecord" } };
            }
            else
            {
                if (!beforeCreateLookupArguments.ContainsKey("SearchField")) beforeCreateLookupArguments.Add("SearchField", FieldFromSearch);
                if (!beforeCreateLookupArguments.ContainsKey("SourceMethod")) beforeCreateLookupArguments.Add("SourceMethod", "CreateOrUpdateRecord");
            }
            beforeCreateLookupHandler.Invoke(SchemaEntity, beforeCreateLookupArguments, UserConnection, beforeCreateLookup);
            if (entityChanged) SchemaEntity.Save(false);
            //if (log && entityChanged) Btech.Base.Log.BtcLogHelperBase.AddRecordLog("entityChangedYes", UserConnection);
            return guid;
        }

        public static Entity CreateOrUpdateRecordEntity(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (row == null) throw new ArgumentNullException(nameof(row));
            Entity SchemaEntity = null;
            if (row.ContainsKey(FieldFromSearch))
            {
                var SearchField = row[FieldFromSearch];
                SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);
            }
            if (SchemaEntity == null)
            {
                SchemaEntity = CreateEntity(Table, UserConnection);
                SchemaEntity.SetColumnValue("Id", Guid.NewGuid());
            }
            SetDictionaryToEntity(row, SchemaEntity, Table, UserConnection);
            return SchemaEntity;
        }

        public static string FindRecordOrCreateLookupFast(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection, string placeholderName = "-")
        {
            if (string.IsNullOrWhiteSpace(FieldFromSearch)) throw new ArgumentNullOrEmptyException(nameof(FieldFromSearch));
            if (string.IsNullOrWhiteSpace(Table)) throw new ArgumentNullOrEmptyException(nameof(Table));
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (row == null) throw new ArgumentNullException(nameof(row));
            var SearchField = row[FieldFromSearch];
            string guid = null; //Changed 03.10.2019, 
            if (!string.IsNullOrWhiteSpace(SearchField))
            {
                guid = Guid.NewGuid().ToString(); //Changed 03.10.2019, 
                                                  //var SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);
                EntitySchema schema = UserConnection.EntitySchemaManager.FindInstanceByName(Table);
                Type type = schema.Columns.GetByColumnValueName(FieldFromSearch).DataValueType.ValueType;
                object searchValue = SearchField;
                if (type == typeof(Guid)) searchValue = new Guid(SearchField);
                Select select = new Select(UserConnection)
                    .Column("Id")
                    .From(Table)
                    .Where(FieldFromSearch).IsEqual(new QueryParameter(searchValue)) as Select;
                bool found = false;

                using (DBExecutor dbExecutor = UserConnection.EnsureDBConnection())
                {
                    using (IDataReader reader = select.ExecuteReader(dbExecutor))
                    {
                        if (reader.Read())
                        {
                            guid = reader.GetColumnValue<string>("Id");
                            found = true;
                        }
                    }
                }
                if (!found)
                {
                    var SchemaEntity = BtcEntityHelperBase.CreateEntity(Table, UserConnection);
                    SchemaEntity.SetColumnValue("Id", Guid.Parse(guid));
                    BtcEntityHelperBase.SetLookupValueToEntity(row, SchemaEntity, Table, UserConnection, placeholderName, false);
                    guid = SchemaEntity.GetTypedColumnValue<string>("Id");
                    SchemaEntity.Save(false);
                }

            }
            return guid;
        }

        public static string FindRecordOrCreateLookup(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection, Action<Entity> beforeCreateLookup = null, Func<string, string, string, Dictionary<string, string>, UserConnection, Entity> lookupCreator = null, Action<Entity> doOnFoundLookup = null, string placeholderName = "-")
        {
            return FindRecordOrCreateLookupV2(Table, FieldFromSearch, row, UserConnection, null, null, beforeCreateLookup, lookupCreator, doOnFoundLookup, placeholderName);
        }

        public static string FindRecordOrCreateLookupV2(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection, IBeforeCreateLookupHandler beforeCreateLookupHandler = null, Dictionary<string, object> beforeCreateLookupArguments = null, Action<Entity> beforeCreateLookup = null, Func<string, string, string, Dictionary<string, string>, UserConnection, Entity> lookupCreator = null, Action<Entity> doOnFoundLookup = null, string placeholderName = "-", bool setEmptyValues = false)
        {
            if (string.IsNullOrWhiteSpace(FieldFromSearch)) throw new ArgumentNullOrEmptyException(nameof(FieldFromSearch));
            if (string.IsNullOrWhiteSpace(Table)) throw new ArgumentNullOrEmptyException(nameof(Table));
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (row == null) throw new ArgumentNullException(nameof(row));
            var SearchField = row[FieldFromSearch];
            string guid = null; //Changed 03.10.2019, 
            if (!string.IsNullOrWhiteSpace(SearchField))
            {
                guid = Guid.NewGuid().ToString(); //Changed 03.10.2019, 
                var SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);
                if (SchemaEntity == null)
                {
                    SchemaEntity = lookupCreator?.Invoke(SearchField, Table, FieldFromSearch, row, UserConnection);
                }
                if (SchemaEntity == null)
                {
                    SchemaEntity = CreateEntity(Table, UserConnection);
                    SchemaEntity.SetColumnValue("Id", Guid.Parse(guid));
                    SetLookupValueToEntity(row, SchemaEntity, Table, UserConnection, placeholderName, setEmptyValues);
                    guid = SchemaEntity.GetTypedColumnValue<Guid>("Id").ToString();
                    if (beforeCreateLookupHandler == null)
                    {
                        if (BtcSysSettingsHelper.SysSettingExists("BtcBeforeCreateLookupHandler", UserConnection))
                        {
                            var handlerName = BtcSysSettingsHelper.GetSysSettingsValue<string>("BtcBeforeCreateLookupHandler", UserConnection);
                            if (!string.IsNullOrWhiteSpace(handlerName))
                            {
                                var customBeforeCreateLookupHandler = Activator.CreateInstance(Type.GetType(handlerName));
                                if (!(customBeforeCreateLookupHandler is IBeforeCreateLookupHandler)) throw new Exception("Invalid class specified in system setting");
                                beforeCreateLookupHandler = customBeforeCreateLookupHandler as IBeforeCreateLookupHandler;
                            }
                        }
                    }
                    if (beforeCreateLookupHandler == null)
                    {
                        beforeCreateLookupHandler = new DefaultBeforeCreateLookupHandler();
                    }
                    if (beforeCreateLookupArguments == null)
                    {
                        beforeCreateLookupArguments = new Dictionary<string, object> { { "SearchField", FieldFromSearch }, { "SourceMethod", "FindRecordOrCreateLookup" } };
                    }
                    else
                    {
                        if (!beforeCreateLookupArguments.ContainsKey("SearchField")) beforeCreateLookupArguments.Add("SearchField", FieldFromSearch);
                        if (!beforeCreateLookupArguments.ContainsKey("SourceMethod")) beforeCreateLookupArguments.Add("SourceMethod", "FindRecordOrCreateLookup");
                    }
                    beforeCreateLookupHandler.Invoke(SchemaEntity, beforeCreateLookupArguments, UserConnection, beforeCreateLookup);
                    SchemaEntity.Save(false);
                }
                else
                {
                    doOnFoundLookup?.Invoke(SchemaEntity);
                    SchemaEntity.Save(false);
                    guid = SchemaEntity.GetTypedColumnValue<Guid>("Id").ToString();
                }

            }
            return guid;
        }

        public static Entity FindRecordOrCreateLookupEntity(string Table, string FieldFromSearch, Dictionary<string, string> row, UserConnection UserConnection)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (row == null) throw new ArgumentNullException(nameof(row));
            var SearchField = row[FieldFromSearch];
            Entity SchemaEntity = null;
            if (SearchField != null && !string.IsNullOrEmpty(SearchField.ToString(CultureInfo.InvariantCulture)))
            {
                SchemaEntity = GetEntity(Table, FieldFromSearch, SearchField, UserConnection);

                if (SchemaEntity == null)
                {
                    SchemaEntity = CreateEntity(Table, UserConnection);
                    SchemaEntity.SetColumnValue("Id", Guid.NewGuid());
                    SetLookupValueToEntity(row, SchemaEntity, Table, UserConnection);
                }

            }
            return SchemaEntity;
        }

        public static bool SetDictionaryToEntity(Dictionary<string, string> data, Entity entity, string Table, UserConnection UserConnection, string placeholderName = "-", bool setEmptyValues = false)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            bool anyColumnChanged = false;
            foreach (var row in data)
            {
                //decimal resD = 0;
                //if (!String.IsNullOrWhiteSpace(row.Value))
                //{
                //if (row.Value == "")
                //{
                //    entity.SetColumnValue(row.Key, "-");
                //}
                //else
                //{
                object value = ConvertTypeValue(Table, row.Key, row.Value, UserConnection, placeholderName);

                if (setEmptyValues || (value != null && !string.IsNullOrEmpty(value.ToString())))
                {
                    var oldValue = entity.GetColumnValue(row.Key);
                    if (!(value == null && oldValue == null) && !(value?.Equals(entity.GetColumnValue(row.Key)) ?? false))
                    {
                        entity.SetColumnValue(row.Key, value);
                        anyColumnChanged = true;
                    }
                }
                //}
                //}
            }
            return anyColumnChanged;
        }

        public static string GetLczValueRecordFromTable(string TableName, string RecordId, string SysCultureId, UserConnection UserConnection)
        {
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            string Table = "Sys" + TableName + "Lcz";
            string Value = "Not found Lcz value";
            if (String.IsNullOrEmpty(RecordId))
            {
                return Value;
            }
            var customQuery = new CustomQuery(UserConnection)
            {
                SqlText = "select RecordId, SysCultureId, Name from " + Table + " where RecordId = '" + RecordId + "' and SysCultureId = '" + SysCultureId + "'"
            };

            using (DBExecutor dbExecutor = UserConnection.EnsureDBConnection())
            {
                using (IDataReader reader = customQuery.ExecuteReader(dbExecutor))
                {
                    while (reader.Read())
                    {
                        Value = reader.GetColumnValue<string>("Name");
                    }
                }
            }
            return Value;
        }

        public static List<Entity> GetEntityListPaged(string entityName, Dictionary<string, object> filters,
                List<string> columns, int pageSize, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true)
        {
            int lastRecordCount = pageSize;
            int pageNumber = 0;
            var entityCollection = new List<Entity>();
            while (lastRecordCount == pageSize)
            {
                var result = GetEntities(entityName, filters, columns, pageNumber, pageSize, UserConnection, useAdminRights, addAllSchemaColumns);
                lastRecordCount = result.Count;
                pageNumber++;
                entityCollection.AddRange(result);
            }
            return entityCollection;
        }
    }

    public class RightFilterOperand
    {
        public object Value { get; set; }
        public FilterComparisonType ComparisonType { get; set; }
    }
    public class RightGroupFilterOperand
    {
        public Dictionary<string, object> Filters { get; set; }
        public LogicalOperationStrict LogicalOperation { get; set; }
    }
    public class RightFilterOperandIsNotNull
    {

    }
    public class ColumnOperand
    {
        public string ColumnName { get; set; }
        public Terrasoft.Common.OrderDirection OrderDirection { get; set; }
        public int OrderPosition { get; set; }
    }

    public interface IBeforeCreateLookupHandler
    {
        void Invoke(Entity entity, Dictionary<string, object> arguments, UserConnection UserConnection, Action<Entity> beforeCreateLookup = null);
    }

    public class DefaultBeforeCreateLookupHandler : IBeforeCreateLookupHandler
    {
        public void Invoke(Entity entity, Dictionary<string, object> arguments, UserConnection UserConnection, Action<Entity> beforeCreateLookup = null)
        {
            beforeCreateLookup?.Invoke(entity);
        }
    }
}