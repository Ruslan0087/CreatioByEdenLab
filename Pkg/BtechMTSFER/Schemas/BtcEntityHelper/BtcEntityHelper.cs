using System;
using System.Collections.Generic;
using System.Linq;
using Terrasoft.Common;
using Terrasoft.Core;
using Terrasoft.Core.DB;
using Terrasoft.Core.Entities;

namespace Btech.Entities
{
    public static class BtcEntityHelper
    {
        public static List<Entity> GetEntityListPaged(
            UserConnection userConnection,
            string entityName,
            Dictionary<string, object> filters,
            List<string> columns,
            int pageSize,
            bool addAllSchemaColumns = true)
        {
            var lastRecordCount = pageSize;
            var pageNumber = 0;
            var entityCollection = new List<Entity>();
            while (lastRecordCount == pageSize)
            {
                var result = GetEntities(userConnection, entityName, filters, columns, pageNumber, pageSize, addAllSchemaColumns);
                lastRecordCount = result.Count;
                pageNumber++;
                entityCollection.AddRange(result);
            }
            return entityCollection;
        }

        public static EntityCollection GetEntities(
            UserConnection userConnection,
            string entityName,
            Dictionary<string, object> filters,
            List<string> columns,
            int pageNumber,
            int pageSize,
            bool addAllSchemaColumns = true)
        {
            if (userConnection == null)
            {
                throw new ArgumentNullException(nameof(userConnection));
            }

            if (columns == null)
            {
                throw new ArgumentNullException(nameof(columns));
            }

            var esq = new EntitySchemaQuery(userConnection.EntitySchemaManager, entityName)
            {
                UseAdminRights = false,
                PrimaryQueryColumn = { IsAlwaysSelect = true }
            };
            esq.AddAllSchemaColumns();
            foreach (var column in columns)
            {
                esq.AddColumn(column);
            }
            if (!addAllSchemaColumns)
            {
                var esqColumns = esq.Columns.ToArray();
                for (var i = esqColumns.Length - 1; i >= 0; i--)
                {
                    var column = esqColumns[i];
                    if (!columns.Contains(column.Path) && column.Path != "Id")
                    {
                        esq.RemoveColumn(column.Path);
                    }
                }
            }
            SetFilters(esq, filters);

            var options = new EntitySchemaQueryOptions()
            {
                PageableRowCount = pageSize,
                RowsOffset = pageNumber * pageSize,
                PageableDirection = PageableSelectDirection.First,
                PageableConditionValues = new Dictionary<string, object>()
            };

            var entities = esq.GetEntityCollection(userConnection, options);

            return entities;
        }

        public static void SetFilters(
            EntitySchemaQuery esq,
            Dictionary<string, object> dFilter)
        {
            SetFilters(esq, esq.Filters, dFilter);
        }

        private static void SetFilters(
            EntitySchemaQuery esq,
            EntitySchemaQueryFilterCollection filterGroup,
            Dictionary<string, object> dFilter)
        {
            if (filterGroup == null)
            {
                throw new ArgumentNullException(nameof(filterGroup));
            }

            if (esq == null)
            {
                throw new ArgumentNullException(nameof(esq));
            }

            if (dFilter == null)
            {
                return;
            }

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
                    SetFilters(esq, currFilterCollections, currGroupFilters.Filters);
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
                    var filter = rightOperation.Value.GetType() == typeof(object[])
                        ? esq.CreateFilterWithParameters(rightOperation.ComparisonType, item.Key,
                            (object[])rightOperation.Value)
                        : esq.CreateFilterWithParameters(rightOperation.ComparisonType, item.Key,
                            rightOperation.Value);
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
    { }
}
