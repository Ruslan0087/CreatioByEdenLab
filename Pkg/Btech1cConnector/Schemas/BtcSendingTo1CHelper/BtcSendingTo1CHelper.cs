using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;
using Terrasoft.Core.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System.Web;
using Btech.Base.Log;
using Btech.Base.Entities;
using Terrasoft.Common;

namespace Btech
{
	class BtcSendingTo1CHelper
	{
		public static void SendEntitiesTo1C(int batchSize, UserConnection UserConnection)
		{
			bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
			try
			{
				var currentDate = DateTime.Now;
				var allIntegrationMappingsCollection = BtcEntityHelperBase.GetEntities(
					"BtcIntegrationMapping",
					new Dictionary<string, object> { { "BtcIsNotBackground", false }, { "BtcIsForSending", true }, { "BtcLastSendingDate", new RightFilterOperandIsNotNull() }, { "BtcParentMapping", null } },
					new List<string> { "BtcBPMEntity.BtcCode" },
					UserConnection
				);
				var recordsByTableCollection = new Dictionary<string, IEnumerable<Entity>>();
				var lastSendingDatesCollection = new Dictionary<Guid, DateTime>();
				lastSendingDatesCollection = allIntegrationMappingsCollection.ToDictionary(
					x => x.GetTypedColumnValue<Guid>("Id"),
					x => x.GetTypedColumnValue<DateTime>("BtcLastSendingDate")
				);
				var minSendingDatePerEntity = allIntegrationMappingsCollection.GroupBy(
					x => x.GetTypedColumnValue<string>("BtcBPMEntity_BtcCode"),
					x => x.GetTypedColumnValue<DateTime>("BtcLastSendingDate")
				).ToDictionary(x => x.Key, x => x.Min());
				var mappingConditionEntityCollection = BtcEntityHelperBase.GetEntities(
				"BtcConditionForIntegrationMapping",
					new Dictionary<string, object>
					{
						{ "BtcIntegrationMapping.BtcParentMapping", null },
						{ "BtcIntegrationMapping.BtcIsForSending", true },
						{ "BtcPurpose", "2FDABFBC-F44B-44D6-A6AE-3989C825319D" } // Для отправки
					},
					new List<string> { "BtcColumn.BtcCode" },
					UserConnection
				).ToLookup(x => x.GetTypedColumnValue<Guid>("BtcIntegrationMappingId"));
				var conditionlessTables = allIntegrationMappingsCollection
					.Where(x => !mappingConditionEntityCollection.Contains(x.PrimaryColumnValue))
					.Select(x => x.GetTypedColumnValue<string>("BtcBPMEntity_BtcCode"))
					.Distinct();
				var mappingsToUpdate = new HashSet<Guid>();
				var esqCollection = new Dictionary<string, EntitySchemaQuery>();
				foreach (var integrationMappingEntity in allIntegrationMappingsCollection)
				{
					var entityName = integrationMappingEntity.GetTypedColumnValue<string>("BtcBPMEntity_BtcCode");
					var entityModifiedDate = integrationMappingEntity.GetTypedColumnValue<DateTime>("BtcLastSendingDate");
					if (entityModifiedDate > minSendingDatePerEntity[entityName])
					{
						entityModifiedDate = minSendingDatePerEntity[entityName];
					}
					var mappingConditionHierarchyLookup = mappingConditionEntityCollection.ToDictionary(x => x.Key, x => x.ToLookup(y => y.GetTypedColumnValue<Guid>("BtcParentConditionId")));
					if (mappingConditionHierarchyLookup.ContainsKey(integrationMappingEntity.PrimaryColumnValue))
					{
						var mappingConditionHierarchyLookupForTable = mappingConditionHierarchyLookup[integrationMappingEntity.PrimaryColumnValue];
						if (!esqCollection.ContainsKey(entityName))
						{
							var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
							esq.AddAllSchemaColumns();
							esq.UseAdminRights = false;
							var mainFilterCollection = new EntitySchemaQueryFilterCollection(esq)
							{
								Name = "MainFilter",
								LogicalOperation = LogicalOperationStrict.And
							};
							mainFilterCollection.Add(esq.CreateFilterWithParameters(FilterComparisonType.Greater, "ModifiedOn", entityModifiedDate));
							var additionaFilterCollection = new EntitySchemaQueryFilterCollection(esq)
							{
								Name = "AdditionalFilter",
								LogicalOperation = LogicalOperationStrict.Or
							};
							mainFilterCollection.Add(additionaFilterCollection);
							esq.Filters.Add(mainFilterCollection);
							esqCollection.Add(entityName, esq);
						}
						EntitySchemaQueryFilterCollection mappingFilter;
						var tableEsq = esqCollection[entityName];
						mappingFilter = new EntitySchemaQueryFilterCollection(tableEsq);
						BtcIntegrationHelper.BuildFilterCollection(mappingConditionHierarchyLookupForTable[Guid.Empty], mappingFilter, mappingConditionHierarchyLookupForTable, tableEsq);
						var additionalFilter = (tableEsq.Filters.FindByName("MainFilter") as EntitySchemaQueryFilterCollection)
								.FindByName("AdditionalFilter") as EntitySchemaQueryFilterCollection;
						if (additionalFilter != null)
						{
							additionalFilter.Add(mappingFilter);
						}
					}
					else
					{
						if (!esqCollection.ContainsKey(entityName))
						{
							var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
							esq.AddAllSchemaColumns();
							esq.UseAdminRights = false;
							var mainFilterCollection = new EntitySchemaQueryFilterCollection(esq)
							{
								Name = "MainFilter",
								LogicalOperation = LogicalOperationStrict.And
							};
							mainFilterCollection.Add(esq.CreateFilterWithParameters(FilterComparisonType.Greater, "ModifiedOn", entityModifiedDate));
							esq.Filters.Add(mainFilterCollection);
							esqCollection.Add(entityName, esq);
						}
						var tableEsq = esqCollection[entityName];
						var mainFilter = tableEsq.Filters.FindByName("MainFilter") as EntitySchemaQueryFilterCollection;
						var additionalFilter = mainFilter.FindByName("AdditionalFilter") as EntitySchemaQueryFilterCollection;
						if (additionalFilter != null)
						{
							mainFilter.Remove(additionalFilter);
						}
					}
				}
				recordsByTableCollection = esqCollection.ToDictionary(x => x.Key, x => GetEntityListPaged(
					x.Value,
					1000,
					UserConnection
				));
				/*BtcLogHelperBase.AddRecordLog("SendingTo1CHelper cycle3 after", JsonConvert.SerializeObject(
					esqCollection.Select(x => x.Value.GetSelectQuery(UserConnection).GetSqlText())), UserConnection);*/
				var recordCollection = recordsByTableCollection.SelectMany(x => x.Value);
				var splitMappings = new List<Dictionary<Guid, IEnumerable<Guid>>>();
				foreach (var recordsByTable in recordsByTableCollection)
				{
					var splitRecordsByTable = recordsByTable.Value
						.Select((x, i) => new { Index = i, Value = x })
						.GroupBy(x => x.Index / 1000)
						.Select(x => x.Select(v => v.Value));
					foreach (var split in splitRecordsByTable)
					{
						var splitMapping = BtcIntegrationHelper.GetMappingIdsForSending(
							recordsByTable.Key,
							split.Select(x => x.GetTypedColumnValue<Guid>("Id")).ToArray(),
							UserConnection).Where(x => x.Key != Guid.Empty).ToDictionary(x => x.Key, x => x.Value);
						//BtcLogHelperBase.AddRecordLog("SendingTo1CHelper cycle2 after", JsonConvert.SerializeObject(lastSendingDatesCollection), UserConnection);
						//BtcLogHelperBase.AddRecordLog("SendingTo1CHelper cycle2 after", JsonConvert.SerializeObject(recordsByTableCollection), UserConnection);
						splitMapping = splitMapping.ToDictionary(
							x => x.Key,
							x => (IEnumerable<Guid>)x.Value.Where(
									y => lastSendingDatesCollection[x.Key] < recordsByTableCollection[recordsByTable.Key].First(z => z.GetTypedColumnValue<Guid>("Id") == y).GetTypedColumnValue<DateTime>("ModifiedOn")
								).ToList()
						);
						splitMappings.Add(splitMapping);
					}
				}
				var mappingCollection = splitMappings.SelectMany(x => x).GroupBy(x => x.Key, x => x.Value).ToDictionary(x => x.Key, x => x.SelectMany(y => y).ToList());
				recordCollection = recordCollection.Where(x => mappingCollection.Any(y => y.Value.Any(z => z == x.GetTypedColumnValue<Guid>("Id"))));
				var batchedRecordCollection = recordCollection
					.Select((y, i) => new { Index = i, Value = y })
					.GroupBy(y => y.Index / batchSize)
					.Select(y => y.Select(v => v.Value));
				var toRevisit = new Dictionary<string, HashSet<Guid>>();
				foreach (var batch in batchedRecordCollection)
				{
					var recordIds = batch.Select(x => x.GetTypedColumnValue<Guid>("Id")).ToArray();
					var recordByTableCollection = batch.ToLookup(x => x.SchemaName);
					var batchMappings = mappingCollection
						.Select(x => new KeyValuePair<Guid, IEnumerable<Guid>>(x.Key, x.Value.Where(y => recordIds.Contains(y))))
						.Where(x => x.Value.Count() != 0)
						.ToDictionary(x => x.Key, x => x.Value);
					foreach (var recordByTable in recordByTableCollection)
					{
						var recordIdsByTable = recordByTable.Select(x => x.GetTypedColumnValue<Guid>("Id")).ToArray();
						if (toRevisit.TryGetValue(recordByTable.Key, out HashSet<Guid> toRevisitByTable))
						{
							toRevisit[recordByTable.Key] = toRevisitByTable.Where(x => !recordIdsByTable.Contains(x)).ToHashSet();
						}
					}
					var results = BtcShapingHelper.BulkSetTo1CV2(recordIds, batchMappings, UserConnection, null, toRevisit);
					foreach (var result in results)
					{
						if (!result.Value)
						{
							if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Неудачная отправка записи " + result.Key, new Exception("Неудачная отправка записи"), UserConnection);
						}
						//else
						//{
						//mappingsToUpdate.Add(batchMappings.Where(x => x.Value.Contains(result.Key)).FirstOrDefault().Key);
						//}
					}
					foreach (var abortedMapping in batchMappings)
					{
						mappingsToUpdate.Add(abortedMapping.Key);
					}
				}
				toRevisit = RevisitRecords(batchSize, toRevisit, UserConnection);
				var filteredIntegrationMappingsCollection = allIntegrationMappingsCollection.Where(x => mappingsToUpdate.Contains(x.GetTypedColumnValue<Guid>("Id")));
				foreach (var entity in filteredIntegrationMappingsCollection)
				{
					entity.SetColumnValue("BtcLastSendingDate", currentDate);
					entity.Save(false);
				}
				/*allIntegrationMappingsCollection.Where(x => mappingsToUpdate.Contains(x.GetTypedColumnValue<Guid>("Id"))).ForEach
				(df
				);*/
			}
			catch (Exception ex)
			{
				if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("SendingTo1CHelper CollectEntitiesToSend1C", ex, UserConnection);
				throw;
			}
		}

		public static void SendEntityTo1C(string entityName, Guid recordId, bool isBackground, UserConnection UserConnection)
		{
			bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
			try
			{
				var record = BtcEntityHelperBase.GetEntity(entityName, recordId, UserConnection);
				var mapping = BtcIntegrationHelper.GetMappingIdsForSending(entityName, new Guid[] { recordId }, UserConnection);
				var results = BtcShapingHelper.BulkSetTo1CV2(new Guid[] { recordId }, mapping, UserConnection);
				foreach (var result in results)
				{
					if (!result.Value)
					{
						if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Неудачная отправка записи " + result.Key, new Exception("Неудачная отправка записи"), UserConnection);
					}
				}
			}
			catch (Exception ex)
			{
				if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("SendingTo1CHelper CollectEntitiesToSend1C", ex, UserConnection);
				throw;
			}
		}

		public static Dictionary<string, HashSet<Guid>> RevisitRecords(int batchSize, Dictionary<string, HashSet<Guid>> toRevisit, UserConnection UserConnection)
		{
			bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
			while (toRevisit.Count > 0)
			{
				var splitMappingsForRevisit = new List<Dictionary<Guid, IEnumerable<Guid>>>();
				var recordsToRevisitByTableCollection = toRevisit.ToDictionary(x => x.Key, x => x.Value);
				foreach (var recordsToRevisitByTable in recordsToRevisitByTableCollection)
				{
					var splitRecordsByTable = recordsToRevisitByTable.Value
						.Select((x, i) => new { Index = i, Value = x })
						.GroupBy(x => x.Index / 1000)
						.Select(x => x.Select(v => v.Value));
					foreach (var split in splitRecordsByTable)
					{
						splitMappingsForRevisit.Add(BtcIntegrationHelper.GetMappingIdsForSending(recordsToRevisitByTable.Key, split.ToArray(), UserConnection));
					}
				}
				var mappingsForRevisit = splitMappingsForRevisit.SelectMany(x => x).GroupBy(x => x.Key, x => x.Value).ToDictionary(x => x.Key, x => x.SelectMany(y => y).ToList());
				var batchedToRevisit = toRevisit.SelectMany(x => x.Value.Select(y => (table: x.Key, id: y)))
					.Select((y, i) => new { Index = i, Value = y })
					.GroupBy(y => y.Index / batchSize)
					.Select(y => y.Select(v => v.Value));
				var newToRevisit = new Dictionary<string, HashSet<Guid>>();
				foreach (var batch in batchedToRevisit)
				{
					var recordIds = batch.Select(x => x.id).ToArray();
					var recordByTableCollection = batch.ToLookup(x => x.table);
					var batchMappings = mappingsForRevisit
						.Select(x => new KeyValuePair<Guid, IEnumerable<Guid>>(x.Key, x.Value.Where(y => recordIds.Contains(y))))
						.Where(x => x.Value.Count() != 0)
						.ToDictionary(x => x.Key, x => x.Value);
					foreach (var recordByTable in recordByTableCollection)
					{
						var recordIdsByTable = recordByTable.Select(x => x.id).ToArray();
						if (newToRevisit.TryGetValue(recordByTable.Key, out HashSet<Guid> toRevisitByTable))
						{
							newToRevisit[recordByTable.Key] = toRevisitByTable.Where(x => !recordIdsByTable.Contains(x)).ToHashSet();
						}
					}
					var results = BtcShapingHelper.BulkSetTo1CV2(recordIds, batchMappings, UserConnection, null, newToRevisit);
					foreach (var result in results)
					{
						if (!result.Value)
						{
							if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Неудачная отправка записи " + result.Key, new Exception("Неудачная отправка записи"), UserConnection);
						}
					}
				}
				toRevisit = newToRevisit;
			}
			return toRevisit;
		}

		public static IEnumerable<Entity> GetEntityListPaged(EntitySchemaQuery esq, int pageSize, UserConnection UserConnection)
		{
			int lastRecordCount = pageSize;
			int pageNumber = 0;
			var entityCollection = new List<Entity>();
			while (lastRecordCount == pageSize)
			{

				var esq2 = new EntitySchemaQuery(esq);
				esq2.UseAdminRights = false;
				var idColumn = esq2.AddColumn("Id");
				idColumn.OrderDirection = OrderDirection.Ascending;
				idColumn.OrderPosition = 1;
				esq2.RowCount = (pageNumber * pageSize) + pageSize;  //Кількість записів в запиті
				esq2.SkipRowCount = pageNumber * pageSize;  // Скільки записів потрібно пропустити
				var additionalFilter = (esq2.Filters.FirstOrDefault(x => x is EntitySchemaQueryFilterCollection) as EntitySchemaQueryFilterCollection).FirstOrDefault(x => x is EntitySchemaQueryFilterCollection) as EntitySchemaQueryFilterCollection;
				if (additionalFilter != null)
				{
					additionalFilter.LogicalOperation = LogicalOperationStrict.Or;
				}

				var result = esq2.GetEntityCollection(UserConnection);
				lastRecordCount = result.Count;
				pageNumber++;
				entityCollection.AddRange(result);
			}
			return entityCollection;
		}

		public static void ResendEntitiesTo1C(int batchSize, UserConnection UserConnection)
		{
			bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
			try
			{
				var maxResendAttempts = BtcSysSettingsHelper.GetSysSettingsValue<int>("BtcResendAttempts1C", UserConnection);
				var entitiesToResend = BtcEntityHelperBase.GetEntityListPaged(
					"BtcErrorQueue1C",
					new Dictionary<string, object>
					{
						{ "BtcResendAttemptsMade", new RightFilterOperand { ComparisonType = FilterComparisonType.Less, Value = maxResendAttempts } },
						{ "BtcStatus",  new RightFilterOperand { ComparisonType = FilterComparisonType.NotEqual, Value = new Guid("bc1c0663-33dc-4585-8d60-d31d7a8ba0ca") } }, //Успішно
					},
					new List<string>(), 1000, UserConnection
				);
				var recordsByTableCollection = entitiesToResend.GroupBy(x => x.GetTypedColumnValue<string>("BtcEntityCode"), x => new Guid(x.GetTypedColumnValue<string>("BtcEntityIdentifier")));
				var recordCollection = recordsByTableCollection.SelectMany(x => x.Select(y => (Schema: x.Key, Id: y)));
				var splitMappings = new List<Dictionary<Guid, IEnumerable<Guid>>>();
				foreach (var recordsByTable in recordsByTableCollection)
				{
					var splitRecordsByTable = recordsByTable
						.Select((x, i) => new { Index = i, Value = x })
						.GroupBy(x => x.Index / 1000)
						.Select(x => x.Select(v => v.Value));
					foreach (var split in splitRecordsByTable)
					{
						var splitMapping = BtcIntegrationHelper.GetMappingIdsForSending(
							recordsByTable.Key,
							split.ToArray(),
							UserConnection).Where(x => x.Key != Guid.Empty).ToDictionary(x => x.Key, x => (IEnumerable<Guid>)x.Value.ToList());
						splitMappings.Add(splitMapping);
					}
				}
				var mappingCollection = splitMappings.SelectMany(x => x).GroupBy(x => x.Key, x => x.Value).ToDictionary(x => x.Key, x => x.SelectMany(y => y).ToList());
				recordCollection = recordCollection.Where(x => mappingCollection.Any(y => y.Value.Any(z => z == x.Id)));
				var batchedRecordCollection = recordCollection
					.Select((y, i) => new { Index = i, Value = y })
					.GroupBy(y => y.Index / batchSize)
					.Select(y => y.Select(v => v.Value));
				var toRevisit = new Dictionary<string, HashSet<Guid>>();
				var sent = new HashSet<string>();
				var entitiesToResendWithUpdated = entitiesToResend.Select(x => new Btc1CEntityWithUpdated { Entity = x }).ToList();
				foreach (var batch in batchedRecordCollection)
				{
					var recordIds = batch.Select(x => x.Id).ToArray();
					var recordByTableCollection = batch.ToLookup(x => x.Schema);
					var batchMappings = mappingCollection
						.Select(x => new KeyValuePair<Guid, IEnumerable<Guid>>(x.Key, x.Value.Where(y => recordIds.Contains(y))))
						.Where(x => x.Value.Any())
						.ToDictionary(x => x.Key, x => x.Value);
					foreach (var recordByTable in recordByTableCollection)
					{
						var recordIdsByTable = recordByTable.Select(x => x.Id).ToArray();
						if (toRevisit.TryGetValue(recordByTable.Key, out HashSet<Guid> toRevisitByTable))
						{
							toRevisit[recordByTable.Key] = toRevisitByTable.Where(x => !recordIdsByTable.Contains(x)).ToHashSet();
						}
					}
					var results = BtcShapingHelper.BulkSetTo1CV2(recordIds, batchMappings, UserConnection, null, toRevisit, null, entitiesToResendWithUpdated);
					foreach (var result in results)
					{
						if (!result.Value)
						{
							sent.Add(result.Key.ToString());
							if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Неудачная отправка записи " + result.Key, new Exception("Неудачная отправка записи"), UserConnection);
						}
						//else
						//{
						//mappingsToUpdate.Add(batchMappings.Where(x => x.Value.Contains(result.Key)).FirstOrDefault().Key);
						//}
					}
				}
				toRevisit = RevisitRecords(batchSize, toRevisit, UserConnection);

				foreach (var entity in entitiesToResendWithUpdated)
				{
					if (entity.WasUpdated) continue;
					var entityWasResent = sent.Contains(entity.Entity.GetTypedColumnValue<string>("BtcEntityIdentifier"));
					if (entityWasResent) continue;
					entity.Entity.SetColumnValue("BtcResendAttemptsMade", entity.Entity.GetTypedColumnValue<int>("BtcResendAttemptsMade") + 1);
					entity.Entity.Save(false);
				}
				/*allIntegrationMappingsCollection.Where(x => mappingsToUpdate.Contains(x.GetTypedColumnValue<Guid>("Id"))).ForEach
				(df
				);*/
			}
			catch (Exception ex)
			{
				if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("SendingTo1CHelper CollectEntitiesToSend1C", ex, UserConnection);
				throw;
			}
		}


	}

}
