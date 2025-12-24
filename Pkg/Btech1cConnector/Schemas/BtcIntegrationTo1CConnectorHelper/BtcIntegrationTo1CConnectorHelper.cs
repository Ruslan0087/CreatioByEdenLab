using Btech.Base.Entities;
using Btech.Base.Log;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using Terrasoft.Core;
using Terrasoft.Core.Entities;

namespace Btech
{

	public class BtcIntegrationTo1CConnectorHelper
	{
		public class Source1C
		{
			public string Source { get; set; }
			public string SourceType { get; set; }
		}

		public class QueryParameter
		{
			public Source1C Source { get; set; }
			public string Type { get; set; }
			public string Value { get; set; }

		}

		public class MappingConfig1CV2 : MappingConfigV2
		{
			public Dictionary<string, string> DocumentType1C { get; set; }
			public Dictionary<(string, string), Source1C> SourcesMap { get; set; }
			public string WhereQuery { get; set; }
			public string CustomQuery { get; set; }
			public string PagingColumn { get; set; }
			public bool IsPagingColumnInfinite { get; set; }
			public bool ReplaceDuringSynchronisationAsChild { get; set; }
			public bool IsPeriodic { get; set; }
			public bool ConductIn1C { get; set; }
			public Dictionary<string, QueryParameter> QueryParameters { get; set; }
			public override Func<Guid, UserConnection, Type, IIntegrationMappingConfig> GetConfigMethod { get; } = GetConfig;
		}

		public static MapingConfig GetOldGetDataConfig(Guid MappingId, UserConnection UserConnection)
		{
			var newConfig = GetConfig(MappingId, UserConnection);
			return GetOldGetDataConfig(newConfig);
		}

		public static MapingConfig GetOldGetDataConfig(MappingConfig1CV2 newConfig)
		{
			var oldConfig = new MapingConfig
			{
				TableBPM = newConfig.TableBPM,
				Table1C = newConfig.TableExternal,
				UserConnection = newConfig.UserConnection,
				SearchField = newConfig.SearchField,
				MapFor1C = new Dictionary<string, string>(),
				MapForDic = new Dictionary<string, string>(),
				DefaultValueDic = new Dictionary<string, string>(),
				TabDic = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>(),
				Column = new List<Object>()
			};
			if ((newConfig.DocumentType1C != null) && !string.IsNullOrWhiteSpace(newConfig.DocumentType1C["GetDataCode"]))
			{
				oldConfig.Table1C = newConfig.DocumentType1C["GetDataCode"] + "." + oldConfig.Table1C;
			}
			
			//BtcLogHelperBase.AddRecordLog("GetOldGetDataConfig_ExternalMap", JsonConvert.SerializeObject(newConfig.ExternalMap), newConfig.UserConnection);

			foreach (var columnSpecificationsCollection in newConfig.ExternalMap)
			{
				foreach (var columnEntity in columnSpecificationsCollection.Value)
				{
					if (!columnEntity.Value.DontReceive)
					{
						if (!string.IsNullOrWhiteSpace(columnEntity.Value.PathToColumn))
						{
							//oldConfig.MapFor1C.Add(columnEntity.Value.PathToColumn, columnSpecificationsCollection.Key);
							oldConfig.Column.Add(columnEntity.Value.PathToColumn);
						}
						if (!string.IsNullOrWhiteSpace(columnEntity.Value.CorrespondingLookup))
						{
							oldConfig.MapForDic.Add(columnSpecificationsCollection.Key, columnEntity.Value.CorrespondingLookup);
						}
						if (!string.IsNullOrWhiteSpace(columnEntity.Value.DefaultValue))
						{
							oldConfig.DefaultValueDic.Add(columnSpecificationsCollection.Key, columnEntity.Value.DefaultValue);
						}
					}
				}
			}
			oldConfig.WhereParametr = new Dictionary<string, Object>();
			oldConfig.QueryDic = new Dictionary<string, QueryConfig>();

			oldConfig.WhereParametr.Add("Table", oldConfig.Table1C);
			oldConfig.WhereParametr.Add("Column", oldConfig.Column);
			if (newConfig.ContainsGroups)
			{
				oldConfig.WhereParametr.Add("Where", @"ЭтоГруппа = Ложь");
				if (!string.IsNullOrWhiteSpace(newConfig.WhereQuery))
				{
					oldConfig.WhereParametr["Where"] = oldConfig.WhereParametr["Where"] + " И " + newConfig.WhereQuery;
				}
			}
			else if (!string.IsNullOrWhiteSpace(newConfig.WhereQuery))
			{
				oldConfig.WhereParametr.Add("Where", newConfig.WhereQuery);
			}
			oldConfig.WhereParametr.Add("PagingColumn", newConfig.PagingColumn);
			oldConfig.WhereParametr.Add("IsPagingColumnInfinite", newConfig.IsPagingColumnInfinite);
			var queryParameterDictionary = new Dictionary<string, object>();
			foreach (var queryParameter in newConfig.QueryParameters)
			{
				var shapingMapingConfig = new ShapingMapingConfig()
				{
					// Невідповідність назв за історичними причинами
					Source = queryParameter.Value.Source.SourceType,
					SourceType = queryParameter.Value.Source.Source,
					Value = queryParameter.Value.Value,
					Type = queryParameter.Value.Type
				};
				queryParameterDictionary.Add(queryParameter.Key, shapingMapingConfig);
			}
			oldConfig.WhereParametr.Add("Query", queryParameterDictionary);
			if (!string.IsNullOrWhiteSpace(newConfig.CustomQuery))
			{
				oldConfig.WhereParametr.Add("CustomQuery", newConfig.CustomQuery);
			}
			return oldConfig;
		}

		public static Dictionary<string, object> GetOldSetDataConfig(MappingConfig1CV2 newConfig)
		{
			string documentType1C = "";
			if ((newConfig.DocumentType1C != null) && !string.IsNullOrWhiteSpace(newConfig.DocumentType1C["SetDataCode"]))
			{
				documentType1C = newConfig.DocumentType1C["SetDataCode"];
			}
			var oldConfig = new Dictionary<string, object>
			{
				{ "TableBPM", newConfig.TableBPM },
				{ "Table", newConfig.TableExternal },
				{ "VidDok", documentType1C },
				{ "BtcGuid1C", "" },
				{ "SearchField", newConfig.SearchField },
				{ "ExternalSearchField", newConfig.ExternalSearchField },
				{ "ChildSearchField", newConfig.ChildSearchField },
				{ "ExternalChildSearchField", newConfig.ExternalChildSearchField },
				{ "DeleteChildren", newConfig.ReplaceDuringSynchronisationAsChild },
				{ "DeleteSpecificChildren", newConfig.DeleteRecordOnSending },
				{ "Periodic", newConfig.IsPeriodic },
				{ "Conduct", newConfig.ConductIn1C },
				{ "All", new Dictionary<string, ShapingMapingConfig>() },
				{ "NewConfigId", newConfig.MappingId},
				{ "DuplicateColumns", new Dictionary<string, List<ShapingMapingConfig>>() }
			};
			var data = (Dictionary<string, ShapingMapingConfig>)oldConfig["All"];
			var duplicateColumns = (Dictionary<string, List<ShapingMapingConfig>>)oldConfig["DuplicateColumns"];
			foreach (var columnSpecificationsCollection in newConfig.ExternalMap)
			{
				foreach (var columnEntity in columnSpecificationsCollection.Value)
				{
					//if (columnEntity.Value.PathToColumn == "Ссылка") continue;
					if (!string.IsNullOrWhiteSpace(columnEntity.Value.PathToColumn) && !columnEntity.Value.DontSend)
					{
						var sourceMapKey = (columnSpecificationsCollection.Key, columnEntity.Value.PathToColumn);
						var shaping = new ShapingMapingConfig() 
						{ 
							NameBPM = columnSpecificationsCollection.Key,
							Name1C = columnEntity.Value.PathToColumn,
							Type = columnEntity.Value.ExternalType,
							Source = newConfig.SourcesMap[sourceMapKey].SourceType,
							SourceType = newConfig.SourcesMap[sourceMapKey].Source,
							Value = !string.IsNullOrWhiteSpace(columnEntity.Value.DefaultValue) ? columnEntity.Value.DefaultValue : null
						};
						if (!data.ContainsKey(columnEntity.Value.PathToColumn))
						{
							data.Add(
								columnEntity.Value.PathToColumn,
								shaping
							);
							duplicateColumns.Add(columnEntity.Value.PathToColumn, new List<ShapingMapingConfig> { shaping });

						}
						else
						{
							duplicateColumns[columnEntity.Value.PathToColumn].Add(shaping);
						}
					}
				}
			}
			var oldChildConfigs = new List<(MappingConfig1CV2 newConfig, Dictionary<string, object> oldConfig)>();
			foreach (MappingConfig1CV2 childMapping in newConfig.ChildConfigs)
			{
				oldChildConfigs.Add((childMapping, GetOldSetDataConfig(childMapping)));
			}
			oldConfig["Children"] = oldChildConfigs;
			return oldConfig;
		}

		public static MappingConfig1CV2 GetConfig(Guid MappingId, UserConnection UserConnection, Type configType = null)
		{
			if (configType == null) configType = typeof(MappingConfig1CV2);
			if (!typeof(MappingConfig1CV2).IsAssignableFrom(configType)) throw new Exception("Config type must inherit from MappingConfig1CV2");
			MappingConfig1CV2 config = BtcIntegrationHelper.GetConfig(MappingId, UserConnection, configType) as MappingConfig1CV2;
			var integrationMappingEntity = BtcEntityHelperBase.GetEntity("BtcIntegrationMapping", MappingId, new List<string> { "Btc1CDocumentType.BtcSetDataCode", "Btc1CDocumentType.BtcGetDataCode", "Btc1CDocumentType.BtcExternalType.BtcCode" }, UserConnection);
			if (integrationMappingEntity == null)
			{
				throw new ArgumentException("Mapping Id not found", "MappingId");
			}
			var documentType = new Dictionary<string, string>
			{
				{ "GetDataCode", integrationMappingEntity.GetTypedColumnValue<string>("Btc1CDocumentType_BtcGetDataCode") },
				{ "SetDataCode", integrationMappingEntity.GetTypedColumnValue<string>("Btc1CDocumentType_BtcSetDataCode") },
				{ "Type", integrationMappingEntity.GetTypedColumnValue<string>("Btc1CDocumentType_BtcExternalType_BtcCode") }
			};
			var whereQuery = integrationMappingEntity.GetTypedColumnValue<string>("BtcQueryWhere");
			var pagingColumn = integrationMappingEntity.GetTypedColumnValue<string>("Btc1CPagingColumn");
			var isPagingColumnInfinite = integrationMappingEntity.GetTypedColumnValue<bool>("BtcIs1CPagingColumnInfinite");
			var replaceDuringSynchronisationAsChild = integrationMappingEntity.GetTypedColumnValue<bool>("BtcReplaceDuringSynchronisationAsChild");
			var isPeriodic = integrationMappingEntity.GetTypedColumnValue<bool>("BtcIsPeriodic");
			var conductIn1C = integrationMappingEntity.GetTypedColumnValue<bool>("BtcConductIn1C");
			var customQuery = integrationMappingEntity.GetTypedColumnValue<string>("BtcCustomQuery");
			config.DocumentType1C = documentType;
			config.WhereQuery = whereQuery;
			config.PagingColumn = pagingColumn;
			config.IsPagingColumnInfinite = isPagingColumnInfinite;
			config.ReplaceDuringSynchronisationAsChild = replaceDuringSynchronisationAsChild;
			config.IsPeriodic = isPeriodic;
			config.ConductIn1C = conductIn1C;
			config.CustomQuery = customQuery;
			var mappingColumnCollection = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingColumn",
				new Dictionary<string, object> { { "BtcIntegrationMapping", MappingId } },
				new List<string> { "BtcBPMColumn.BtcCode", "BtcSource.BtcSource", "BtcSource.BtcSourceType" },
				UserConnection);
			config.SourcesMap = new Dictionary<(string, string), Source1C>();
			foreach (var columnSpecificationCollection in config.ExternalMap)
			{
				/*var mappingColumnEntity = mappingColumnCollection.Find("BtcBPMColumn_BtcCode", columnEntity.Key);
				if (mappingColumnEntity == null)
				{
					mappingColumnEntity = mappingColumnCollection.Find("Name", columnEntity.Key.Substring(1));
					//BtcLogHelperBase.AddRecordLog("Test", Entity.SerializeToJson(mappingColumnEntity), UserConnection);
				}*/
				foreach (var columnEntity in columnSpecificationCollection.Value)
				{
					var columnName = columnEntity.Value.PathToColumn;
					if (columnName.ToUpperInvariant().Contains(" КАК "))
					{
						columnName = columnName.Substring(columnName.ToUpperInvariant().IndexOf(" КАК ") + 5);
					}
					else
					{
						if (columnName.StartsWith("Ссылка.")) columnName = columnName.Replace("Ссылка.", "");
						columnName = columnName.Replace(".", "");
						if (columnName.Contains("("))
						{
							var columnNameSplit = columnName.Split('(');
							var functionName = columnNameSplit[0];
							columnName = columnNameSplit[1].Substring(0, columnNameSplit[1].Length - 1) + functionName;
						}
					}
					columnEntity.Value.CleanPathToColumn = columnName;
					var mappingColumnEntity = mappingColumnCollection.Find("Id", columnEntity.Key);
					if (mappingColumnEntity == null) continue;
					/*BtcLogHelperBase.AddRecordLog(JsonConvert.SerializeObject(new {
						key = (columnSpecificationCollection.Key, columnEntity.Value.PathToColumn),
						value = new Source1C { Source = mappingColumnEntity.GetTypedColumnValue<string>("BtcSource_BtcSource"), SourceType = mappingColumnEntity.GetTypedColumnValue<string>("BtcSource_BtcSourceType") }
					}), UserConnection);*/
					config.SourcesMap.Add((columnSpecificationCollection.Key, columnEntity.Value.PathToColumn),
						new Source1C { Source = mappingColumnEntity.GetTypedColumnValue<string>("BtcSource_BtcSource"), SourceType = mappingColumnEntity.GetTypedColumnValue<string>("BtcSource_BtcSourceType") }
					);
				}
			}
			config.QueryParameters = new Dictionary<string, QueryParameter>();
			var queryParameterCollection = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingQueryParameter",
			 	new Dictionary<string, object> { { "BtcIntegrationMapping", MappingId } },
				new List<string> { "Btc1CType.BtcCode", "Btc1CSource.BtcSource", "Btc1CSource.BtcSourceType" },
				UserConnection);
			foreach (var queryParameterEntity in queryParameterCollection)
			{
				var value = BtcIntegrationHelper.ExpandMacro(queryParameterEntity.GetTypedColumnValue<string>("BtcValue"), false);
				var queryParameter = new QueryParameter()
				{
					Type = queryParameterEntity.GetTypedColumnValue<string>("Btc1CType_BtcCode"),
					Value = value.GetType() == typeof(DateTime) ? ((DateTime)value).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) : value.ToString(),
					Source = new Source1C
					{
						Source = queryParameterEntity.GetTypedColumnValue<string>("Btc1CSource_BtcSource"),
						SourceType = queryParameterEntity.GetTypedColumnValue<string>("Btc1CSource_BtcSourceType")
					}
				};
				config.QueryParameters.Add(queryParameterEntity.GetTypedColumnValue<string>("Name"), queryParameter);
			}
			return config;
		}
	}
}