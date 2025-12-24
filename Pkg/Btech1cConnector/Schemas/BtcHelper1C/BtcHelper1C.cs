using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

using System.Web;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.ServiceModel.Activation;
using System.Text.RegularExpressions;
using Btech.Base.Log;
using Btech.Base.Entities;
using System.Diagnostics;
using System.Reflection;
using System.Data;
using System.Data.Common;

namespace Btech
{

    public class MapingConfig
    {
        public string TableBPM { get; set; }
        public string Table1C { get; set; }
        public IMaping1C Map { get; set; }
        public Dictionary<string, object> WhereParametr { get; set; }
        public Dictionary<string, QueryConfig> QueryDic { get; set; }
        public List<Object> Column { get; set; }
        public Dictionary<string, string> MapFor1C { get; set; }
        public Dictionary<string, string> MapForDic { get; set; }
        public Dictionary<string, string> DefaultValueDic { get; set; }
        public Dictionary<string, Dictionary<string, Dictionary<string, string>>> TabDic { get; set; }
        public List<KeyValuePair<string, string>> Macros { get; set; } = new List<KeyValuePair<string, string>>();
        public string Method1C { get; set; } = "GetData";
        public string SearchField { get; set; } = "BtcGuid1C";
        public UserConnection UserConnection { get; set; } = null;
    }

    public class QueryConfig
    {
        public string Name1C { get; set; }
        public string Type { get; set; }
        public string SourceType { get; set; }
        public string Source { get; set; }
        public string Value { get; set; }
    }

    public class BtcHelper1C
    {
        public static Guid CultureId { get; set; }
        public static string Status { get; set; }

        public static string DateLastSync(string Table, bool Write = false, object Date = null, UserConnection UserConnection = null)
        {
            string DateString = "";
            if (UserConnection == null)
            {
                UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];
            }
            var BtcLastSyncEnt = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "BtcLastSync");
            BtcLastSyncEnt.AddAllSchemaColumns();
            BtcLastSyncEnt.UseAdminRights = false;
            BtcLastSyncEnt.Filters.Add(BtcLastSyncEnt.CreateFilterWithParameters(FilterComparisonType.Equal, "Name", Table));
            var BtcAnnualPlanCollection = BtcLastSyncEnt.GetEntityCollection(UserConnection);
            foreach (Entity ent in BtcAnnualPlanCollection)
            {
                if (Write)
                {
                    ent.SetColumnValue("BtcLastDate", ((DateTime)Date));
                    ent.Save();
                    DateString = "Save";
                }
                else
                {
                    DateString = ent.GetTypedColumnValue<DateTime>("BtcLastDate").ToUniversalTime().ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                }
            }
            return DateString;
        }

        public static string DateLastSyncV2(string table, bool write = false, object date = null, UserConnection UserConnection = null)
        {
            string DateString = "";
            if (UserConnection == null)
            {
                UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];
            }
            var BtcLastSyncEnt = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "BtcLastSync");
            BtcLastSyncEnt.AddAllSchemaColumns();
            BtcLastSyncEnt.UseAdminRights = false;
            BtcLastSyncEnt.Filters.Add(BtcLastSyncEnt.CreateFilterWithParameters(FilterComparisonType.Equal, "Name", table));
            var lastSyncDate = BtcLastSyncEnt.GetEntityCollection(UserConnection);
            foreach (Entity ent in lastSyncDate)
            {
                if (write)
                {
                    ent.SetColumnValue("BtcLastDate", (DateTime)date);
                    ent.Save();
                    DateString = "Save";
                }
                else
                {
                    DateString = ent.GetTypedColumnValue<DateTime>("BtcLastDate").ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                }
            }
            return DateString;
        }

        public static string CurrencyFrom1C(string Top, UserConnection UserConnection = null)
        {
            var config = new MapingConfig
            {
                TableBPM = "Currency",
                Table1C = "Справочник.Валюты",
                UserConnection = UserConnection,

                MapFor1C = new Dictionary<string, string>(),
                MapForDic = new Dictionary<string, string>(),
                DefaultValueDic = new Dictionary<string, string>(),
                TabDic = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>()
            };

            var Mapp = new BtcMappingFor1C();
            //Dictionary<string, string> Map = 
            //
            Mapp.GetMaping(config);
            config.WhereParametr = new Dictionary<string, Object>();
            config.QueryDic = new Dictionary<string, QueryConfig>();
            config.Column = new List<Object>
            {
                "Ссылка",
                "НаименованиеПолное"
            };

            config.WhereParametr.Add("Table", config.Table1C);
            config.WhereParametr.Add("Column", config.Column);
            config.WhereParametr.Add("Top", Top);
            string res = ReadDate_Main(config);
            return res;
        }

        public static string UserFrom1C(string Top)
        {
            var config = new MapingConfig
            {
                TableBPM = "Contact",
                Table1C = "Справочник.Пользователи",

                MapFor1C = new Dictionary<string, string>(),
                MapForDic = new Dictionary<string, string>(),
                DefaultValueDic = new Dictionary<string, string>()
            };

            var Mapp = new BtcMappingFor1C();
            //Dictionary<string, string> Map = 
            Mapp.GetMaping(config);

            config.WhereParametr = new Dictionary<string, Object>();
            config.Column = new List<Object>
            {
                "Наименование",
                "Ссылка"
            };
            config.WhereParametr.Add("Table", config.Table1C);
            config.WhereParametr.Add("Column", config.Column);
            config.WhereParametr.Add("Top", Top);
            config.WhereParametr.Add("Where", @"ЭтоГруппа = Ложь");
            string res = ReadDate_Main(config);
            return res;

        }

        public static string AccountFrom1C(string Top)
        {
            var config = new MapingConfig
            {
                TableBPM = "Account",
                Table1C = "Справочник.Контрагенты",

                MapFor1C = new Dictionary<string, string>(),
                MapForDic = new Dictionary<string, string>(),
                DefaultValueDic = new Dictionary<string, string>(),
                TabDic = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>()
            };

            var Mapp = new BtcMappingFor1C();
            //Dictionary<string, string> Map = 
            Mapp.GetMaping(config);

            config.WhereParametr = new Dictionary<string, Object>();
            config.QueryDic = new Dictionary<string, QueryConfig>();
            config.Column = new List<Object>
            {
                "Наименование",
                "Ссылка",
                "НаименованиеПолное",
                "Код"
            };

            config.WhereParametr.Add("Table", config.Table1C);
            config.WhereParametr.Add("Column", config.Column);
            config.WhereParametr.Add("Top", Top);
            config.WhereParametr.Add("Where", @"ЭтоГруппа = Ложь");
            string res = ReadDate_Main(config);
            return res;

        }

        public static string OrganizationFrom1C(string Top)
        {
            var config = new MapingConfig
            {
                TableBPM = "Account",
                Table1C = "Справочник.Организации",

                MapFor1C = new Dictionary<string, string>(),
                MapForDic = new Dictionary<string, string>(),
                DefaultValueDic = new Dictionary<string, string>(),
                TabDic = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>()
            };

            var Mapp = new BtcMappingFor1C();
            //Dictionary<string, string> Map = 
            Mapp.GetMaping(config);
            config.DefaultValueDic.Add("TypeId", "57412fad-53e6-df11-971b-001d60e938c6");

            config.WhereParametr = new Dictionary<string, Object>();
            config.QueryDic = new Dictionary<string, QueryConfig>();
            config.Column = new List<Object>
            {
                "Наименование",
                "Ссылка",
                "НаименованиеПолное",
                "Код"
            };

            config.WhereParametr.Add("Table", config.Table1C);
            config.WhereParametr.Add("Column", config.Column);
            config.WhereParametr.Add("Top", Top);
            string res = ReadDate_Main(config);
            return res;

        }

        public static string OrderFrom1C(string Top)
        {
            var config = new MapingConfig
            {
                TableBPM = "Order",
                Table1C = "Документ.ПлатежноеПоручениеВходящее",


                MapFor1C = new Dictionary<string, string>(),
                MapForDic = new Dictionary<string, string>(),
                DefaultValueDic = new Dictionary<string, string>(),
                TabDic = new Dictionary<string, Dictionary<string, Dictionary<string, string>>>()
            };

            var Mapp = new BtcMappingFor1C();
            //Dictionary<string, string> Map = 
            Mapp.GetMaping(config);

            config.WhereParametr = new Dictionary<string, Object>();
            config.QueryDic = new Dictionary<string, QueryConfig>();
            config.Column = new List<Object>();

            //string LastSyncDate = 
            DateLastSync(config.Table1C);
            DateTime SyncDate = DateTime.Now.ToUniversalTime();
            config.Column.Add("Ссылка");
            config.Column.Add("Номер");
            config.Column.Add("НомерВходящегоДокумента");
            config.Column.Add("Организация");
            config.Column.Add("Контрагент");
            config.Column.Add("Оплачено");
            config.Column.Add("СуммаДокумента");
            config.Column.Add("НазначениеПлатежа");
            config.Column.Add("Подразделение");
            config.Column.Add("Комментарий");
            config.Column.Add("Проведен");
            config.Column.Add("Ответственный");
            config.Column.Add("Дата");
            config.Column.Add("ДатаВходящегоДокумента");
            config.Column.Add("ДатаОплаты");

            config.WhereParametr.Add("Table", config.Table1C);
            config.WhereParametr.Add("Column", config.Column);
            config.WhereParametr.Add("Top", Top);

            string res = ReadDate_Main(config);
            //LastSyncDate = 
            DateLastSync(config.Table1C, true, SyncDate);
            return res;

        }

        public static string GetFrom1CV2(string Top, Guid MappingId, UserConnection UserConnection = null, List<string> Results = null)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            Status = "Start";
            Guid oldCulture = UserConnection.CurrentUser.SysCultureId;
            if (CultureId == Guid.Empty)
            {
                Guid culture;
                if (BtcSysSettingsHelper.SysSettingExists("BtcIntegrationCulture", UserConnection))
                {
                    culture = BtcSysSettingsHelper.GetSysSettingsValue<Guid>("BtcIntegrationCulture", UserConnection);
                }
                else
                {
                    culture = new Guid("1A778E3F-0A8E-E111-84A3-00155D054C03"); //ru-Ru
                }
                CultureId = culture;
                UserConnection.CurrentUser.SysCultureId = culture;
            }
            else
            {
                UserConnection.CurrentUser.SysCultureId = CultureId;
            }
            var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(MappingId, UserConnection);
            var config = BtcIntegrationTo1CConnectorHelper.GetOldGetDataConfig(newConfig);
            config.WhereParametr.Add("Top", Top);
            if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("1c integration started: " + MappingId.ToString(), UserConnection);
            string res = ReadDate_Main(config, Results, newConfig, ProcessRecords);
            if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("1c integration finished: " + MappingId.ToString(), UserConnection);
            if (UserConnection.CurrentUser.SysCultureId != oldCulture) UserConnection.CurrentUser.SysCultureId = oldCulture;
            return res;
        }

        public static string GetFrom1CSinceDateInChunks(string Top, Guid MappingId, string dateColumn, DateTime startDate, DateTime endDate, int unitsInChunk, bool useMonths, UserConnection UserConnection = null)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            Status = "Start";
            Guid oldCulture = UserConnection.CurrentUser.SysCultureId;
            if (CultureId == Guid.Empty)
            {
                Guid culture;
                if (BtcSysSettingsHelper.SysSettingExists("BtcIntegrationCulture", UserConnection))
                {
                    culture = BtcSysSettingsHelper.GetSysSettingsValue<Guid>("BtcIntegrationCulture", UserConnection);
                }
                else
                {
                    culture = new Guid("1A778E3F-0A8E-E111-84A3-00155D054C03"); //ru-Ru
                }
                CultureId = culture;
                UserConnection.CurrentUser.SysCultureId = culture;
            }
            else
            {
                UserConnection.CurrentUser.SysCultureId = CultureId;
            }
            var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(MappingId, UserConnection);
            var config = BtcIntegrationTo1CConnectorHelper.GetOldGetDataConfig(newConfig);
            config.WhereParametr.Add("Top", Top);
            var dates = new List<DateTime>();
            while (startDate < endDate)
            {
                dates.Add(startDate);
                if (useMonths) startDate = startDate.AddMonths(unitsInChunk);
                else startDate = startDate.AddDays(unitsInChunk);
            }
            dates.Add(endDate);
            var dateStrings1c = dates.Select(x => x.ToString("ДАТАВРЕМЯ(yyyy,M,d,H,m,s)", CultureInfo.InvariantCulture)).ToArray();
            var queryConditions = new List<string>();
            for (int i = 0; i < dateStrings1c.Length - 1; i++)
            {
                queryConditions.Add(dateColumn + " МЕЖДУ " + dateStrings1c[i] + " И " + dateStrings1c[i + 1]);
            }
            string preexistingConditions = null;
            if (config.WhereParametr.TryGetValue("Where", out object whereVal))
            {
                preexistingConditions = whereVal as string;
            }
            else
            {
                preexistingConditions = "";
            }
            string res = "None";
            foreach (var queryCondition in queryConditions)
            {
                if (string.IsNullOrWhiteSpace(preexistingConditions))
                {
                    config.WhereParametr["Where"] = queryCondition;
                }
                else
                {
                    config.WhereParametr["Where"] = "(" + preexistingConditions + ") И (" + queryCondition + ")";
                }
                var results = new List<string>();
                res = ReadDate_Main(config, results, newConfig, ProcessRecords);
                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Unit done", MappingId.ToString() + ": " + results.Count(), queryCondition, UserConnection);
            }
            if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("1c integration finished", UserConnection);
            if (UserConnection.CurrentUser.SysCultureId != oldCulture) UserConnection.CurrentUser.SysCultureId = oldCulture;
            return res;
        }

        public static string GetSpecific1CFrom1CV2(Guid mappingId, string[] recordIds, UserConnection UserConnection = null, List<string> records = null)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            if (recordIds == null) throw new ArgumentNullException(nameof(recordIds));
            Guid oldCulture = UserConnection.CurrentUser.SysCultureId;
            if (CultureId == Guid.Empty)
            {
                Guid culture;
                if (BtcSysSettingsHelper.SysSettingExists("BtcIntegrationCulture", UserConnection))
                {
                    culture = BtcSysSettingsHelper.GetSysSettingsValue<Guid>("BtcIntegrationCulture", UserConnection);
                }
                else
                {
                    culture = new Guid("1A778E3F-0A8E-E111-84A3-00155D054C03"); //ru-Ru
                }
                CultureId = culture;
                UserConnection.CurrentUser.SysCultureId = culture;
            }
            else
            {
                UserConnection.CurrentUser.SysCultureId = CultureId;
            }
            Status = "Start";
            var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(mappingId, UserConnection);
            //BtcLogHelperBase.AddRecordLog("GetSpecific1CFrom1CV2", JsonConvert.SerializeObject(newConfig), UserConnection);
            var config = BtcIntegrationTo1CConnectorHelper.GetOldGetDataConfig(newConfig);
            config.WhereParametr.Add("Top", int.MaxValue.ToString(CultureInfo.InvariantCulture));
            bool dontSortFullQueries1C = BtcSysSettingsHelper.SysSettingExists("BtcDontSortFullQueries1C", UserConnection) && BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcDontSortFullQueries1C", UserConnection);
            if (dontSortFullQueries1C) config.WhereParametr["PagingColumn"] = "-";
            var originalQuery = new Dictionary<string, object>(config.WhereParametr["Query"] as Dictionary<string, object>);
            string originalWhere = null;
            if (config.WhereParametr.ContainsKey("Where"))
            {
                originalWhere = config.WhereParametr["Where"] as string;
            }
            //BtcLogHelperBase.AddRecordLog("GetSpecific1CFrom1CV3", JsonConvert.SerializeObject(config), UserConnection);
            string res = GetSpecificRecordsByConfig(recordIds, newConfig, config, originalQuery, originalWhere, records);
            if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("1c integration finished", UserConnection);
            if (UserConnection.CurrentUser.SysCultureId != oldCulture) UserConnection.CurrentUser.SysCultureId = oldCulture;
            return res;
        }

        public static string GetUnconditionalSpecificFrom1CV2(Guid mappingId, string[] recordIds, UserConnection UserConnection = null, List<string> results = null)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            if (recordIds == null) throw new ArgumentNullException(nameof(recordIds));
            Guid oldCulture = UserConnection.CurrentUser.SysCultureId;
            if (CultureId == Guid.Empty)
            {
                Guid culture;
                if (BtcSysSettingsHelper.SysSettingExists("BtcIntegrationCulture", UserConnection))
                {
                    culture = BtcSysSettingsHelper.GetSysSettingsValue<Guid>("BtcIntegrationCulture", UserConnection);
                }
                else
                {
                    culture = new Guid("1A778E3F-0A8E-E111-84A3-00155D054C03"); //ru-Ru
                }
                CultureId = culture;
                UserConnection.CurrentUser.SysCultureId = culture;
            }
            else
            {
                UserConnection.CurrentUser.SysCultureId = CultureId;
            }
            Status = "Start";
            var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(mappingId, UserConnection);
            var config = BtcIntegrationTo1CConnectorHelper.GetOldGetDataConfig(newConfig);
            config.WhereParametr.Add("Top", int.MaxValue.ToString(CultureInfo.InvariantCulture));
            bool dontSortFullQueries1C = BtcSysSettingsHelper.SysSettingExists("BtcDontSortFullQueries1C", UserConnection) && BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcDontSortFullQueries1C", UserConnection);
            if (dontSortFullQueries1C) config.WhereParametr["PagingColumn"] = "-";
            var originalQuery = new Dictionary<string, object>(config.WhereParametr["Query"] as Dictionary<string, object>);
            string originalWhere = null;
            config.WhereParametr["Where"] = "";
            string res = GetSpecificRecordsByConfig(recordIds, newConfig, config, originalQuery, originalWhere, results);
            if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("1c integration finished", UserConnection);
            if (UserConnection.CurrentUser.SysCultureId != oldCulture) UserConnection.CurrentUser.SysCultureId = oldCulture;
            return res;
        }

        public static string GetSpecificRecordsByConfig(string[] recordIds, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 newConfig, MapingConfig config, Dictionary<string, object> originalQuery, string originalWhere, List<string> results = null)
        {
            var query = new Dictionary<string, object>(originalQuery);
            config.WhereParametr["Query"] = query;
            string res = "";
            int counter = 0;
            var specificRecordsWhere = "";
            var splitRecordIds = recordIds.Select((x, i) => new { Index = i, Value = x })
                            .GroupBy(x => x.Index / 100)
                            .Select(x => x.Select(v => v.Value));
            string source;
            string sourceType;
            string type;
            if (newConfig.ExternalSearchField == "Ссылка")
            {
                source = newConfig.DocumentType1C["SetDataCode"];
                sourceType = newConfig.TableExternal.Split(new String[] { "." }, StringSplitOptions.None).FirstOrDefault();
                type = "LookUp";
            }
            else
            {
                if (newConfig.SourcesMap.ContainsKey((newConfig.SearchField, newConfig.ExternalSearchField)))
                {
                    var columnSource = newConfig.SourcesMap[(newConfig.SearchField, newConfig.ExternalSearchField)];
                    source = columnSource.SourceType;
                    sourceType = columnSource.Source;
                    type = string.IsNullOrWhiteSpace(source) && string.IsNullOrWhiteSpace(sourceType) ? "" : "LookUp";
                }
                //else throw new Exception("Identifier column must be Ссылка or have a source definition");
                else
                {
                    source = "";
                    sourceType = "";
                    type = "";
                }
            }
            foreach (var split in splitRecordIds)
            {
                counter = 0;
                foreach (var recordId in split)
                {
                    var shapingMapingConfig = new ShapingMapingConfig()
                    {
                        Source = source,
                        SourceType = sourceType,
                        Value = recordId.ToString(CultureInfo.InvariantCulture),
                        Type = type
                    };
                    query.Add("Record" + counter, shapingMapingConfig);
                    //var extField = newConfig.ExternalMap[newConfig.SearchField].FirstOrDefault(x => x.Value.PathToColumn == newConfig.ExternalSearchField).Value?.CleanPathToColumn;
                    string extField = "";
                    if (newConfig.ExternalSearchField.ToUpperInvariant().Contains(" КАК "))
                    {
                        extField = newConfig.ExternalSearchField.Substring(0, newConfig.ExternalSearchField.ToUpperInvariant().IndexOf(" КАК "));
                        if (extField.StartsWith("(")) extField = extField.Trim('(', ')');
                    }
                    if (string.IsNullOrWhiteSpace(extField)) extField = newConfig.ExternalSearchField;
                    specificRecordsWhere += extField + " = &Record" + counter + " ИЛИ ";
                    counter++;
                }
                specificRecordsWhere = specificRecordsWhere.Substring(0, specificRecordsWhere.Length - 5);
                if (originalWhere != null)
                {
                    config.WhereParametr["Where"] = "(" + specificRecordsWhere + ") И (" + originalWhere + ")";
                }
                else
                {
                    config.WhereParametr["Where"] = specificRecordsWhere;
                }
                //BtcLogHelperBase.AddRecordLog("GetSpecific1CFrom1CV4", JsonConvert.SerializeObject(config), newConfig.UserConnection);
                res = ReadDate_Main(config, results, newConfig, ProcessRecords);
                query = new Dictionary<string, object>(originalQuery);
                config.WhereParametr["Query"] = query;
                specificRecordsWhere = "";
            }
            return res;
        }

        public static readonly Func<MapingConfig, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2, JToken, UserConnection, string> ProcessRecords = (MapingConfig Config, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 NewConfig, JToken jToken, UserConnection userConnection) =>
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", userConnection);
            Status += jToken.Path;
            //var columns = new Dictionary<string, List<ExternalColumnObject>>();
            var columns = new Dictionary<string, ExternalColumnObject>();
            foreach (JProperty record in jToken)
            {
                var specificationCollection = NewConfig.ExternalMap.Select(x => new KeyValuePair<string, KeyValuePair<Guid, ExternalColumnSpecification>>(x.Key, x.Value.Find(y => y.Value.CleanPathToColumn == record.Name))).Where(x => x.Value.Value != null).ToDictionary(x => x.Key, x => x.Value);
                //BtcLogHelperBase.AddRecordLog("Test3", JsonConvert.SerializeObject(NewConfig.ExternalMap.Select(x => new KeyValuePair<string, KeyValuePair<Guid, ExternalColumnSpecification>>(x.Key, x.Value.Find(y => y.Value.CleanPathToColumn == record.Name))).Where(x => x.Value.Value != null).ToDictionary(x => x.Key, x => x.Value)), userConnection);
                foreach (var specification in specificationCollection)
                {
                    var columnCollection = new List<ExternalColumnObject>();
                    var val = record.Value.Type != JTokenType.Date ? record.Value.ToString() : ((DateTime)(record).Value).ToString("yyyy-MM-ddTHH:mm:ss");
                    //if (specification.Key == "") BtcLogHelperBase.AddRecordLog("ProcessRecords", JsonConvert.SerializeObject(new { specification.Key, ext = new ExternalColumnObject(specification.Value.Value, val) }), JsonConvert.SerializeObject(specificationCollection) + "//" + JsonConvert.SerializeObject(record), userConnection);
                    if (specification.Key != "_") columns.Add(specification.Key, new ExternalColumnObject(specification.Value.Value, val));
                }
            }
            //BtcLogHelperBase.AddRecordLog("Test3", JsonConvert.SerializeObject(columns), userConnection);
            bool skipErrors = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcSkipErrors1C", userConnection);
            string Record = "";
            try
            {
                Record = BtcIntegrationHelper.AddRecordToBpm(NewConfig, columns, userConnection);
                ProcessChildRecords(NewConfig, Record, columns[NewConfig.SearchField].Value, userConnection);
            }
            catch (Exception ex)
            {
                AddErrorInObjectLog(NewConfig, columns, Record, ex, userConnection);
                if (skipErrors)
                {
                    Record = ex.Message;
                    if (isEnabledLogs1C)
                    {
                        BtcLogHelperBase.AddRecordLogEx("Error__ReadDate_Main  " + Config.TableBPM, ex, userConnection);
                        BtcLogHelperBase.AddRecordLog("Error__ReadDate_Main_json", jToken.ToString(), userConnection);
                    }
                }
                else throw;
            }
            return Record;
        };

        private static void AddErrorInObjectLog(BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 newConfig, Dictionary<string, ExternalColumnObject> columns, string recordId, Exception ex, UserConnection UserConnection)
        {
            var logEntity = BtcEntityHelperBase.CreateEntity("BtcObjectsWithError", UserConnection);
            logEntity.SetColumnValue("BtcUpdateDate", DateTime.Now);
            if (newConfig != null)
            {
                logEntity.SetColumnValue("BtcGuid1C", columns[newConfig.SearchField].Value);
                logEntity.SetColumnValue("BtcName1C", newConfig.TableExternal);
                var namesIn1C = new[] { "Представление", "Наименование", "Номер" };
                BtcLogHelperBase.AddRecordLog("columns", JsonConvert.SerializeObject(columns), UserConnection);
                BtcLogHelperBase.AddRecordLog("Array.IndexOf", JsonConvert.SerializeObject(columns.Select(x => new
                {
                    name = x.Key,
                    indexIs = Array.IndexOf(namesIn1C, x.Value.Specification.CleanPathToColumn) != -1,
                    index = Array.IndexOf(namesIn1C, x.Value.Specification.CleanPathToColumn),
                    _object = x.Value
                })), UserConnection);
                if (columns.Any(x => Array.IndexOf(namesIn1C, x.Value.Specification.CleanPathToColumn) != -1))
                {
                    string nameIn1C = "";
                    foreach (var nameOfColumn in namesIn1C)
                    {
                        BtcLogHelperBase.AddRecordLog("Enter " + nameOfColumn, UserConnection);
                        var selectedColumns = columns.Where(x => x.Value.Specification.CleanPathToColumn == nameOfColumn);
                        var columnIn1C = selectedColumns.FirstOrDefault(x => x.Value.Specification.PathToColumn == nameOfColumn);
                        BtcLogHelperBase.AddRecordLog("selectedColumns", JsonConvert.SerializeObject(selectedColumns), UserConnection);
                        BtcLogHelperBase.AddRecordLog("columnIn1C", JsonConvert.SerializeObject(columnIn1C), UserConnection);
                        if (columnIn1C.Equals(default(KeyValuePair<string, ExternalColumnObject>)))
                        {
                            columnIn1C = selectedColumns.FirstOrDefault();
                            BtcLogHelperBase.AddRecordLog("columnIn1C2", JsonConvert.SerializeObject(columnIn1C), UserConnection);
                        }
                        if (columnIn1C.Equals(default(KeyValuePair<string, ExternalColumnObject>)))
                        {
                            BtcLogHelperBase.AddRecordLog("continue", UserConnection);
                            continue;
                        }
                        nameIn1C = columnIn1C.Value.Value;
                        break;
                    }
                    logEntity.SetColumnValue("BtcNameIn1C", nameIn1C);
                }
                string nameCreatio = "";
                Guid recordGuid = default;
                var entitySchema = ((EntitySchemaManager)UserConnection.GetSchemaManager("EntitySchemaManager")).FindInstanceByName(newConfig.TableBPM);
                if (entitySchema != null)
                {
                    Type type = entitySchema.Columns.GetByColumnValueName(newConfig.SearchField).DataValueType.ValueType;
                    object searchValue = columns[newConfig.SearchField].Value;
                    if (type == typeof(Guid)) searchValue = new Guid(columns[newConfig.SearchField].Value);
                    var hasName = false;
                    Select select = new Select(UserConnection)
                        .Column("Id");
                    if (entitySchema.PrimaryDisplayColumn != null)
                    {
                        hasName = true;
                        select = select.Column(entitySchema.PrimaryDisplayColumn.Name);
                    }
                    select = select.From(newConfig.TableBPM)
                    .Where(newConfig.SearchField).IsEqual(new QueryParameter(searchValue)) as Select;
                    using (DBExecutor dbExecutor = UserConnection.EnsureDBConnection())
                    {
                        using (IDataReader reader = select.ExecuteReader(dbExecutor))
                        {
                            if (reader.Read())
                            {
                                recordGuid = reader.GetColumnValue<Guid>("Id");
                                if (hasName) nameCreatio = reader.GetColumnValue<string>(entitySchema.PrimaryDisplayColumn.Name);
                            }
                        }
                    }
                    logEntity.SetColumnValue("BtcIdInCreatio", recordGuid);
                    logEntity.SetColumnValue("BtcNameInCreatio", nameCreatio);

                }
                logEntity.SetColumnValue("BtcCode", newConfig.TableBPM);
            }
            var error = "";
            BtcLogHelperBase.AddRecordLog("ex.Message", ex.Message, UserConnection);
            BtcLogHelperBase.AddRecordLog("recordId", recordId, UserConnection);
            if (string.IsNullOrWhiteSpace(recordId) || Guid.TryParse(recordId, out Guid _))
            {
                error = ex.Message;
            }
            else
            {
                error = recordId;
            }
            logEntity.SetColumnValue("BtcError", error);
            logEntity.Save(false);
        }

        private static void ProcessChildRecords(BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 parentRecordConfig, string recordId, string externalRecordId, UserConnection UserConnection)
        {
            var childConfigs = parentRecordConfig.ChildConfigs;
            foreach (BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 childConfig in childConfigs)
            {
                if (!childConfig.IsForReceiving) continue;
                var config = BtcIntegrationTo1CConnectorHelper.GetOldGetDataConfig(childConfig);
                if (!config.WhereParametr.ContainsKey("Where") || string.IsNullOrWhiteSpace(config.WhereParametr["Where"].ToString()))
                {
                    config.WhereParametr["Where"] = childConfig.ExternalSearchField + " = &ProcessChildRecordsParentRecord";
                }
                else
                {
                    config.WhereParametr["Where"] = childConfig.ExternalSearchField + " = &ProcessChildRecordsParentRecord И (" + config.WhereParametr["Where"] + ")";
                }
                config.WhereParametr.Add("Top", int.MaxValue.ToString(CultureInfo.InvariantCulture));
                bool dontSortFullQueries1C = BtcSysSettingsHelper.SysSettingExists("BtcDontSortFullQueries1C", UserConnection) && BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcDontSortFullQueries1C", UserConnection);
                if (dontSortFullQueries1C) config.WhereParametr["PagingColumn"] = "-";
                var queryParameterDictionary = config.WhereParametr["Query"] as Dictionary<string, object>;
                var shapingMapingConfig = new ShapingMapingConfig()
                {
                    SourceType = parentRecordConfig.TableExternal,
                    Source = parentRecordConfig.DocumentType1C["SetDataCode"],
                    Value = externalRecordId,
                    Type = parentRecordConfig.DocumentType1C["Type"]
                };
                queryParameterDictionary.Add("ProcessChildRecordsParentRecord", shapingMapingConfig);
                if (childConfig.ReplaceDuringSynchronisationAsChild)
                {
                    ClearChildRecords(childConfig, recordId);
                }
                var results = new List<string>();
                string res = ReadDate_Main(config, results, childConfig, ProcessRecords);
                if (!string.IsNullOrWhiteSpace(res) && !Guid.TryParse(res, out Guid _)) throw new Exception("Error in child records");
                //BtcLogHelperBase.AddRecordLog("ColumnCycleStart", JsonConvert.SerializeObject(results), JsonConvert.SerializeObject(childConfig), UserConnection);
                if (childConfig.DeleteRecordOnReceiving) DeleteFilteredChildren(recordId, childConfig, results, UserConnection);
            }
        }

        private static void DeleteFilteredChildren(string parentId, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 childConfig, List<string> existing, UserConnection UserConnection)
        {
            var configs = new List<Dictionary<string, object>>();
            var deletingConditionEntityCollection = BtcEntityHelperBase.GetEntities(
                "BtcConditionForIntegrationMapping",
                new Dictionary<string, object>
                {
                        { "BtcIntegrationMapping", childConfig.MappingId },
                        { "BtcPurpose", "DA1C1CE6-EC92-4FA0-A96C-B2C31BA68177" } // Для удаления
				},
                new List<string> { "BtcColumn.BtcCode" },
                UserConnection
            );
            var mappingConditionHierarchy = deletingConditionEntityCollection.ToLookup(y => y.GetTypedColumnValue<Guid>("BtcParentConditionId"));
            var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, childConfig.TableBPM);
            var columnCode = childConfig.SearchField;
            string cleanColumnCode;
            if (columnCode != "Id" && columnCode.EndsWith("Id", StringComparison.InvariantCulture))
            {
                cleanColumnCode = columnCode.Substring(0, columnCode.Length - 2);
            }
            else
            {
                cleanColumnCode = columnCode;
            }
            esq.AddAllSchemaColumns();
            esq.UseAdminRights = false;
            esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, cleanColumnCode, parentId.ToString(CultureInfo.InvariantCulture)));
            //BtcLogHelperBase.AddRecordLog("Exists", JsonConvert.SerializeObject(existing), UserConnection);
            if (existing.Count > 0) esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.NotEqual, "Id", existing));
            EntitySchemaQueryFilterCollection mappingFilter;
            mappingFilter = new EntitySchemaQueryFilterCollection(esq);
            BtcIntegrationHelper.BuildFilterCollection(mappingConditionHierarchy[Guid.Empty], mappingFilter, mappingConditionHierarchy, esq);
            esq.Filters.Add(mappingFilter);
            var records = esq.GetEntityCollection(UserConnection);
            for (int i = records.Count - 1; i >= 0; i--)
            {
                records[i].Delete();
            }
        }

        private static void ClearChildRecords(BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 childConfig, string parentRecord)
        {
            var searchField = childConfig.SearchField;
            searchField = (searchField != "Id" && searchField.EndsWith("Id", StringComparison.InvariantCulture)) ? searchField.Substring(0, searchField.Length - 2) : searchField;
            var childEntities = BtcEntityHelperBase.GetEntities(childConfig.TableBPM, new Dictionary<string, object> { { searchField, parentRecord } }, childConfig.UserConnection);
            for (int i = childEntities.Count - 1; i >= 0; i--)
            {
                childEntities[i].Delete();
            }
        }

        public static string ReadDate_Main(MapingConfig Config, List<string> Results = null, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 NewConfig = null, Func<MapingConfig, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2, JToken, UserConnection, string> AddToBPMMethod = null, int wasCalled = 0)
        {

            if (Config == null) throw new ArgumentNullException(nameof(Config));
            Status = "StartRead";
            int arrVCount = 0; int PageCount = 0;
            string json1c = "";
            string jsonBPM = "";
            string serviceJson = "";
            UserConnection UserConnection = null;
            if (Config.UserConnection == null)
            {
                UserConnection = (UserConnection)HttpContext.Current.Session["UserConnection"];
            }
            else
            {
                UserConnection = Config.UserConnection;
            }
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            string BtcMain1CLogin = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMain1CLogin");
            string BtcMain1CPass = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMain1CPass");

            string res = "";
            object customQueryAsObject = null;
            if (Results == null) Results = new List<string>();
            var certCallback = System.Net.ServicePointManager.ServerCertificateValidationCallback;
            try
            {

                if (BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIgnoreCertifcateErrors", UserConnection))
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        ((sender, certificate, chain, sslPolicyErrors) => true);
                using (WebReference_Main1C.WebServiceForBPM service = new WebReference_Main1C.WebServiceForBPM(UserConnection))
                {
                    service.SoapVersion = System.Web.Services.Protocols.SoapProtocolVersion.Soap12;
                    service.Credentials = new System.Net.NetworkCredential(BtcMain1CLogin, BtcMain1CPass);
                    //serviceJson = JsonConvert.SerializeObject(service);
                    if (Config.WhereParametr.ContainsKey("Page"))
                    {
                        Config.WhereParametr["Page"] = 0;
                    }
                    else
                    {
                        Config.WhereParametr.Add("Page", 0);
                    }

                    do
                    {
                        if ((bool)SysSettings.GetValue(UserConnection, "BtcStopIntegration"))
                        {
                            return "Stopped";
                        }
                        var top = Convert.ToInt32(Config.WhereParametr["Top"], CultureInfo.InvariantCulture);
                        if (top == -1 || top == int.MaxValue)
                        {
                            Config.WhereParametr.Remove("Page");
                            Config.WhereParametr["Top"] = int.MaxValue.ToString(CultureInfo.InvariantCulture);
                            bool dontSortFullQueries1C = BtcSysSettingsHelper.SysSettingExists("BtcDontSortFullQueries1C", UserConnection) && BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcDontSortFullQueries1C", UserConnection);
                            if (dontSortFullQueries1C) Config.WhereParametr["PagingColumn"] = "-";
                            Status = "Unpaged " + Config.TableBPM + "|" + Config.Table1C + "; ";
                        }
                        else
                        {
                            Config.WhereParametr["Page"] = (Convert.ToInt32(Config.WhereParametr["Top"], CultureInfo.InvariantCulture) * PageCount).ToString(CultureInfo.InvariantCulture);
                            Status = Config.WhereParametr["Page"].ToString() + Config.TableBPM + "|" + Config.Table1C + "; ";
                        }
                        Config.WhereParametr.TryGetValue("CustomQuery", out customQueryAsObject);
                        string customQuery = customQueryAsObject as string;
                        if (!string.IsNullOrWhiteSpace(customQuery))
                        {
                            if (customQuery.IndexOf("{Where}") >= 0)
                            {
                                string where;
                                if (!Config.WhereParametr.ContainsKey("Where"))
                                {
                                    where = "ИСТИНА";
                                }
                                else
                                {
                                    where = Config.WhereParametr["Where"] as string ?? "ИСТИНА";
                                }
                                Config.WhereParametr["CustomQuery"] = Regex.Replace(customQuery, @"(?<!\\){Where}", where);
                            }
                        }
                        jsonBPM = JsonConvert.SerializeObject(Config.WhereParametr, Formatting.Indented);
                        //serviceJson = JsonConvert.SerializeObject(Config, Formatting.Indented);
                        var stopwatch = Stopwatch.StartNew();
                        json1c = service.CallOperation(Config.Method1C, jsonBPM);
                        byte[] buffer = Convert.FromBase64String(json1c);
                        json1c = Encoding.UTF8.GetString(buffer);
                        if (json1c.Substring(0, 1) != "{")
                        {
                            json1c = json1c.Remove(0, 1);
                        }
                        JObject jO = JObject.Parse(json1c);
                        stopwatch.Stop();
                        var elapsedTime = stopwatch.ElapsedMilliseconds;
                        var dColumns = jO.Properties().ToArray().ToDictionary(x => x.Name, x => x.Value.ToString());
                        foreach (var item in dColumns)
                        {
                            var tValue = jO[item.Key];
                            var arrV = JToken.Parse(tValue.ToString()).AsEnumerable().ToArray();
                            arrVCount = arrV.Count();
                            if (isEnabledLogs1C) BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, arrVCount, false, null, UserConnection);
                            if (!string.IsNullOrWhiteSpace(NewConfig?.MacrosName))
                            {
                                var macros = NewConfig.MacrosName.Split('.');
                                var macrosMethod = macros[macros.Length - 1];
                                var macrosClass = string.Join(".", macros, 0, macros.Length - 1);
                                Type Class = Type.GetType(macrosClass);
                                MethodInfo info = Class.GetMethod(macrosMethod, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
                                var value = info.Invoke(Class, new object[] { NewConfig, Config, Results, arrV, NewConfig.MacrosArguments });
                            }
                            else
                            {
                                foreach (var jToken in arrV)
                                {
                                    string status;
                                    if (Config.WhereParametr.TryGetValue("Page", out object page))
                                    {
                                        status = Config.WhereParametr["Page"].ToString() + "; ";
                                    }
                                    else
                                    {
                                        status = "Unpaged; ";
                                    }
                                    status = status + jToken.Path + "; ";
                                    Status += status;
                                    //BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, 1, false, jToken.ToString().Substring(0, Math.Min(jToken.ToString().Length, 250)), UserConnection);
                                    if (AddToBPMMethod == null)
                                    {
                                        Results.Add(BtcEntityHelperFor1C.AddRecordFrom1CDictonary(Config, jToken, UserConnection));
                                    }
                                    else
                                    {
                                        Results.Add(AddToBPMMethod.Invoke(Config, NewConfig, jToken, UserConnection));
                                        //BtcLogHelperBase.AddRecordLog("Record", JsonConvert.SerializeObject(Results), UserConnection);
                                    }
                                }
                            }
                            PageCount++;
                        }
                    } while (arrVCount >= Convert.ToInt32(Config.WhereParametr["Top"], CultureInfo.InvariantCulture));
                    if (Results.Count > 0) res = Results.LastOrDefault();
                }
            }
            catch (Exception ex)
            {
                if (isEnabledLogs1C)
                {
                    BtcLogHelperBase.AddRecordLogEx("Error__ReadDate_Main  " + Config.TableBPM, ex, UserConnection);
                    BtcLogHelperBase.AddRecordLog("Error__ReadDate_Main_json", json1c, jsonBPM, UserConnection);
                }
                //BtcLogHelperBase.AddRecordLog("Error__ReadDate_Main_Service", serviceJson, UserConnection);
                res = ex.Message + " StackTrace " + ex.StackTrace + "PageCount  " + PageCount.ToString(CultureInfo.InvariantCulture) + "json1c  " + json1c;
                var toBeCalled = BtcSysSettingsHelper.GetSysSettingsValue<int>("BtcRepeatRequestsCount1C", UserConnection);
                if (toBeCalled > wasCalled) res = ReadDate_Main(Config, Results, NewConfig, AddToBPMMethod, wasCalled + 1);
            }
            finally
            {
                if (customQueryAsObject != null) Config.WhereParametr["CustomQuery"] = customQueryAsObject;
                System.Net.ServicePointManager.ServerCertificateValidationCallback = certCallback;
            }
            return res;
        }

        public static string Process1CQueueByLastSyncDate(UserConnection UserConnection)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            string result = "";
            bool useStock = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcUseStock1CQueue", UserConnection);
            if (useStock)
            {
                string LastSyncDate = DateLastSyncV2("Последняя интеграция (очередь 1С)", false, null, UserConnection);
                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Syncing for date", LastSyncDate, UserConnection);
                DateTime.TryParseExact(LastSyncDate, "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime LastSyncDateDateTime);
                var res = Process1CQueue(LastSyncDateDateTime, UserConnection, null, "РегистрСведений.BtcОчередьДляCreatio", "ДатаОбновления");
                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Date Changed To", res.Item2.ToString("dd.MM.yyyy HH:mm:ss"), UserConnection);
                DateLastSyncV2("Последняя интеграция (очередь 1С)", true, res.Item2, UserConnection);
                result += res.Item1;
            }
            bool useVersions = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcUseVersions1CAsQueue", UserConnection);
            if (useVersions)
            {
                string LastSyncDate = DateLastSyncV2("Последняя интеграция (версии 1С)", false, null, UserConnection);
                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Syncing versions for date", LastSyncDate, UserConnection);
                DateTime.TryParseExact(LastSyncDate, "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime LastSyncDateDateTime);
                var tablePartsVersionsCondition = GetTablePartsForVersionsCondition(UserConnection);
                var objectsForVersionsCondition = GetObjectsForVersionsCondition(tablePartsVersionsCondition, UserConnection);

                var objectColumnFromVersions = BtcSysSettingsHelper.SysSettingExists("BtcObjectColumnFromVersions", UserConnection) ? BtcSysSettingsHelper.GetSysSettingsValue<string>("BtcObjectColumnFromVersions", UserConnection) : "Объект";
                var res = Process1CQueue(
                    LastSyncDateDateTime,
                    UserConnection,
                    new List<string> { objectColumnFromVersions, "ДатаВерсии как ДатаОбновления", "ТИПЗНАЧЕНИЯ(Объект) как НазваниеОбъекта" },
                    "РегистрСведений.ВерсииОбъектов",
                    "ДатаВерсии",
                    objectsForVersionsCondition,
                    tablePartsVersionsCondition
                );
                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Date of versions Changed To", res.Item2.ToString("dd.MM.yyyy HH:mm:ss"), UserConnection);
                DateLastSyncV2("Последняя интеграция (версии 1С)", true, res.Item2, UserConnection);
                result += res.Item1;
            }
            return result;
        }

        private static List<BtcTablePart1C> GetTablePartsForVersionsCondition(UserConnection UserConnection)
        {
            Select select = new Select(UserConnection)
                    .Column("BtcTablePartForVersionsIn1C", "Name")
                    .Column("BtcTablePartForVersionsIn1C", "BtcMapping")
                    .Column("BtcTablePartForVersionsIn1C", "BtcTablePartColumn")
                    .Column("BtcTablePartForVersionsIn1C", "BtcTableParentConnectionColumn")
                    .Column("BtcTablePartForVersionsIn1C", "BtcTablePartName")
                    .Column("BtcTablePartForVersionsIn1C", "BtcSendParameterAsText")
                    .Column("Btc1CDocumentType", "BtcGetDataCode").As("BtcGetDataCode")
                    .Column("Btc1CDocumentType", "BtcSetDataCode").As("BtcSetDataCode")
                    .From("BtcTablePartForVersionsIn1C")
                    .LeftOuterJoin("Btc1CDocumentType")
                    .On("BtcTablePartForVersionsIn1C", "BtcType1CId")
                    .IsEqual("Btc1CDocumentType", "Id") as Select;
            List<BtcTablePart1C> versionedTables = new List<BtcTablePart1C>();
            using (DBExecutor dbExecutor = UserConnection.EnsureDBConnection())
            {
                using (var reader = select.ExecuteReader(dbExecutor))
                {
                    while (reader.Read())
                    {
                        var tableParentConnectionColumn = reader.GetColumnValue<string>("BtcTableParentConnectionColumn");
                        versionedTables.Add(new BtcTablePart1C
                        {
                            ParentName = reader.GetColumnValue<string>("Name"),
                            TableName = reader.GetColumnValue<string>("BtcTablePartName"),
                            TableColumn = reader.GetColumnValue<string>("BtcTablePartColumn"),
                            Mapping = reader.GetColumnValue<string>("BtcMapping"),
                            TypeGet = reader.GetColumnValue<string>("BtcGetDataCode"),
                            TypeSet = reader.GetColumnValue<string>("BtcSetDataCode"),
                            TableParentConnectionColumn = tableParentConnectionColumn.IsNullOrWhiteSpace() ? "Ссылка" : tableParentConnectionColumn,
                            SendParameterAsText = reader.GetColumnValue<bool>("BtcSendParameterAsText")
                        });
                    }
                }
            }
            return versionedTables;
        }

        private static string GetObjectsForVersionsCondition(List<BtcTablePart1C> tablePartsVersionsCondition, UserConnection UserConnection)
        {
            Select select = new Select(UserConnection)
                    .Column("Name")
                    .From("BtcVersioned1CObjects") as Select;
            HashSet<string> versionedObjects = new HashSet<string>();
            using (DBExecutor dbExecutor = UserConnection.EnsureDBConnection())
            {
                using (var reader = select.ExecuteReader(dbExecutor))
                {
                    while (reader.Read())
                    {
                        versionedObjects.Add(reader.GetColumnValue<string>("Name"));
                    }
                }
            }
            foreach (var tablePart in tablePartsVersionsCondition)
            {
                versionedObjects.Add(tablePart.TypeGet + "." + tablePart.ParentName);
            }
            string condition = null;
            if (versionedObjects.Count > 0)
            {
                condition = "(ТИПЗНАЧЕНИЯ(Объект) В (";
                foreach (var versionedObject in versionedObjects)
                {
                    condition += "ТИП(" + versionedObject + "), ";
                }
                condition = condition.Substring(0, condition.Length - 2) + "))";
            }
            return condition;
        }

        public static (string, DateTime) Process1CQueue(
            DateTime date, UserConnection UserConnection, List<string> columnsToAdd = null, string table1C = "РегистрСведений.BtcОчередьДляCreatio",
            string dateColumn = "ДатаОбновления",
            string extraConditions = null,
            List<BtcTablePart1C> tableParts = null
        )
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            Guid oldCulture = UserConnection.CurrentUser.SysCultureId;
            if (CultureId == Guid.Empty)
            {
                Guid culture;
                if (BtcSysSettingsHelper.SysSettingExists("BtcIntegrationCulture", UserConnection))
                {
                    culture = BtcSysSettingsHelper.GetSysSettingsValue<Guid>("BtcIntegrationCulture", UserConnection);
                }
                else
                {
                    culture = new Guid("1A778E3F-0A8E-E111-84A3-00155D054C03"); //ru-Ru
                }
                CultureId = culture;
                UserConnection.CurrentUser.SysCultureId = culture;
            }
            else
            {
                UserConnection.CurrentUser.SysCultureId = CultureId;
            }
            var lastDate = date;
            var (columns, conditionParameters) = Get1CColumnsForConditions(UserConnection);
            columns.Remove("Ссылка");
            columns = columns.Select(x => x.StartsWith(@"""") ? x.Substring(1, x.IndexOf('"', 1) - 1) : "Объект." + x).ToList();
            if (columnsToAdd == null || columnsToAdd.Count == 0)
            {
                columns.Add("*");
            }
            else
            {
                foreach (var column in columnsToAdd)
                {
                    columns.Add(column);
                }
            }
            var secondShift = 0;
            if (BtcSysSettingsHelper.SysSettingExists("BtcQueueTurnbackTime1C", UserConnection))
            {
                secondShift = BtcSysSettingsHelper.GetSysSettingsValue<int>("BtcQueueTurnbackTime1C", UserConnection);
            }
            conditionParameters.Add("Дата", new ShapingMapingConfig()
            {
                Value = date.AddSeconds(-secondShift).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture),
                Type = "Date"
            });
            var limitRowCount = false;
            var rowLimit = 0;
            if (BtcSysSettingsHelper.SysSettingExists("BtcIsLimitedQueueRowCount1C", UserConnection))
            {
                limitRowCount = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsLimitedQueueRowCount1C", UserConnection);
            }
            if (limitRowCount && BtcSysSettingsHelper.SysSettingExists("BtcQueueRowCountLimit1C", UserConnection))
            {
                rowLimit = BtcSysSettingsHelper.GetSysSettingsValue<int>("BtcQueueRowCountLimit1C", UserConnection);
            }
            var config = new MapingConfig
            {
                Table1C = table1C,
                Method1C = "GetData",
                Column = columns.ToList<object>()
            };
            config.WhereParametr = new Dictionary<string, object>
            {
                { "Table", config.Table1C },
                { "Top", rowLimit <= 0 ? int.MaxValue.ToString(CultureInfo.InvariantCulture) : rowLimit.ToString(CultureInfo.InvariantCulture)},
                { "Where", $@"{dateColumn} >= &Дата" + (!string.IsNullOrWhiteSpace(extraConditions) ? $@" И ({extraConditions})" : "") },
                { "PagingColumn", dateColumn },
                { "Query", conditionParameters},
                { "Column", config.Column }
            };
            //if (columns.Any(x => x.Contains("&")))  
            Status = "StartRead";
            string json1c = "";
            string jsonBPM = "";
            string BtcMain1CLogin = (string)SysSettings.GetValue(UserConnection, "BtcMain1CLogin");
            string BtcMain1CPass = (string)SysSettings.GetValue(UserConnection, "BtcMain1CPass");

            string res = "";
            string changeDateText = null;
            string lastChangeDateText = "init";
            //var logText = "";
            //var extLog = (string)SysSettings.GetValue(UserConnection, "SiteUrl");
            var certCallback = System.Net.ServicePointManager.ServerCertificateValidationCallback;
            try
            {
                if (BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIgnoreCertifcateErrors", UserConnection))
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        ((sender, certificate, chain, sslPolicyErrors) => true);
                using (WebReference_Main1C.WebServiceForBPM service = new WebReference_Main1C.WebServiceForBPM(UserConnection))
                {
                    service.SoapVersion = System.Web.Services.Protocols.SoapProtocolVersion.Soap12;
                    service.Credentials = new System.Net.NetworkCredential(BtcMain1CLogin, BtcMain1CPass);
                    Status = "Before Call";
                    jsonBPM = JsonConvert.SerializeObject(config.WhereParametr, Formatting.Indented);
                    var stopwatch = Stopwatch.StartNew();
                    json1c = service.CallOperation(config.Method1C, jsonBPM);
                    Status = "After Call";
                    byte[] buffer = Convert.FromBase64String(json1c);
                    json1c = Encoding.UTF8.GetString(buffer);
                    if (json1c.Substring(0, 1) != "{")
                    {
                        json1c = json1c.Remove(0, 1);
                    }
                    JObject jO = JObject.Parse(json1c);
                    stopwatch.Stop();
                    var elapsedTime = stopwatch.ElapsedMilliseconds;
                    var arrV = jO?.Properties()?.FirstOrDefault()?.Value.ToArray() ?? new JToken[] { };
                    //BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, arrV.Length, false, "Запрос в очередь.", UserConnection);

                    var objectsByTableLookup =
                        arrV.Where(x => !string.IsNullOrWhiteSpace(x["НазваниеОбъекта"].ToString())).ToLookup(
                            x => x["НазваниеОбъекта"].ToString(),
                            x =>
                            {
                                //BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, 1, false, "Очередь:" + x.ToString().Substring(0, Math.Min(x.ToString().Length, 242)), UserConnection);
                                var dic = x.ToDictionary(
                                    y => ((JProperty)y).Name,
                                    y => ((JProperty)y).Value.Type != JTokenType.Date ? ((JProperty)y).Value.ToString() : ((DateTime)((JProperty)y).Value).ToString("yyyy-MM-ddTHH:mm:ss")
                                );
                                changeDateText = dic["ДатаОбновления"];
                                if (string.IsNullOrWhiteSpace(changeDateText)) return null;
                                if (!DateTime.TryParseExact(changeDateText, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime changeDate))
                                {
                                    if (!DateTime.TryParseExact(changeDateText, "dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out changeDate))
                                    {
                                        if (!DateTime.TryParse(changeDateText, CultureInfo.InvariantCulture, DateTimeStyles.None, out changeDate))
                                        {
                                            if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("DateError: Wrong date format", changeDateText, UserConnection);
                                            DateTime.Parse(changeDateText);
                                        }
                                    }
                                }
                                //if (extLog) logText += (x["НазваниеОбъекта"].ToString() + "||"+ x["Объект"].ToString() + ": " + changeDateText + "$" + changeDate.ToString("dd.MM.yyyy HH:mm:ss"), UserConnection) + "\n";
                                if (changeDate > lastDate)
                                {
                                    lastDate = changeDate;
                                    lastChangeDateText = changeDateText;
                                }
                                dic.Remove("ДатаОбновления");
                                dic.Remove("НазваниеОбъекта");
                                var id = dic["Объект"];
                                dic.Remove("Объект");
                                dic.Add("Ссылка", id);
                                dic = dic.ToDictionary(y => y.Key.StartsWith("Объект", StringComparison.InvariantCulture) ? y.Key.Substring(6) : y.Key, y => y.Value);
                                return dic;
                            }
                    ).ToDictionary(x => x.Key, x => x.GroupBy(y => y["Ссылка"]).Select(y => y.FirstOrDefault())); ;
                    if (isEnabledLogs1C) BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, arrV.Length, false, $"Запрос в {table1C}. From "
                     + date.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + " to " + lastDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) + "/" + lastChangeDateText, UserConnection);
                    var mappingsList = new Dictionary<string, Dictionary<Guid, IEnumerable<string>>>();
                    //BtcLogHelperBase.AddRecordLog("ProcessQueue", JsonConvert.SerializeObject(objectsByTableLookup), UserConnection);
                    //if (extLog) logText += JsonConvert.SerializeObject(objectsByTableLookup) + "\n";
                    /*if (objectsByTableLookup.Any(x => string.IsNullOrWhiteSpace(x.Key)))
					{
						BtcLogHelperBase.AddRecordLog("Warning__Process1CQueue_MalformedInput", json1c, jsonBPM, UserConnection);
						return Process1CQueue(date, UserConnection);
					}*/
                    foreach (var tableLookup in objectsByTableLookup)
                    {
                        //var table = tableLookup.Where(x => x != null);
                        if (tableLookup.Value.Any(x => x == null))
                        {
                            if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Warning__Process1CQueue_MalformedInput", json1c, jsonBPM, UserConnection);
                            return Process1CQueue(date, UserConnection, columnsToAdd, table1C, dateColumn, extraConditions, tableParts);
                        }
                        mappingsList.Add(tableLookup.Key, BtcIntegrationHelper.GetMappingIdsForReceiving(tableLookup.Key, tableLookup.Value.Select(x => x["Ссылка"]).ToArray(), tableLookup.Value.ToDictionary(x => x["Ссылка"]), UserConnection));
                    }
                    //BtcLogHelperBase.AddRecordLog("ProcessQueue", JsonConvert.SerializeObject(mappingsList), UserConnection);
                    foreach (var mapping in mappingsList)
                    {
                        //BtcLogHelperBase.AddRecordLog("Process1CQueue", JsonConvert.SerializeObject(mapping), UserConnection);
                        var results = mapping.Value.Select(x => GetSpecific1CFrom1CV2(x.Key, x.Value.ToArray(), UserConnection)).Select(x => string.IsNullOrWhiteSpace(x) || Guid.TryParse(x, out Guid _)).ToArray();
                        bool skipErrors = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcSkipErrors1C", UserConnection);
                        if (results.Any(x => !x) && !skipErrors) throw new Exception("Queue request interrupted");
                    }
                    if (tableParts != null && tableParts.Count > 0)
                    {
                        PullTableParts(tableParts, objectsByTableLookup, isEnabledLogs1C, UserConnection);
                    }
                    //if (logText != "") BtcLogHelperBase.AddRecordLog("ProcessQueueExtLog", "", logText, UserConnection);
                    Status = "Done";
                }
                if (date == lastDate) lastDate = lastDate.AddSeconds(1);
            }
            catch (Exception ex)
            {
                AddErrorInObjectLog(null, null, ex.Message, ex, UserConnection);
                if (isEnabledLogs1C)
                {
                    BtcLogHelperBase.AddRecordLogEx("Error__Process1CQueue", ex, UserConnection);
                    BtcLogHelperBase.AddRecordLog("Error__Process1CQueue_json", json1c, jsonBPM, UserConnection);
                    if (changeDateText != null) BtcLogHelperBase.AddRecordLog("Error__Process1CQueue_changeDate", changeDateText, UserConnection);
                }
                res = ex.Message + " StackTrace " + ex.StackTrace + "json1c  " + json1c;
                lastDate = date;
            }
            finally
            {
                if (UserConnection.CurrentUser.SysCultureId != oldCulture) UserConnection.CurrentUser.SysCultureId = oldCulture;
                System.Net.ServicePointManager.ServerCertificateValidationCallback = certCallback;
            }
            return (res, lastDate);
        }

        private static void PullTableParts(List<BtcTablePart1C> tableParts, Dictionary<string, IEnumerable<Dictionary<string, string>>> objectsByTableLookup, bool isEnabledLogs1C, UserConnection UserConnection)
        {
            //BtcLogHelperBase.AddRecordLog("PullTableParts", JsonConvert.SerializeObject(tableParts) + "\n" + JsonConvert.SerializeObject(objectsByTableLookup), UserConnection);
            var conditionParameters = new Dictionary<string, object>();
            var conditionParameterCounter = 0;
            var customQuery = "";
            var first = true;
            foreach (var objectByTableLookup in objectsByTableLookup)
            {
                conditionParameterCounter = 0;
                var tablePartsByTable = tableParts.Where(x => x.ParentName == objectByTableLookup.Key);
                if (tablePartsByTable == null || !tablePartsByTable.Any()) continue;
                foreach (var record in objectByTableLookup.Value)
                {
                    conditionParameters.Add(objectByTableLookup.Key + conditionParameterCounter, new ShapingMapingConfig()
                    {
                        // Невідповідність назв за історичними причинами
                        Source = tablePartsByTable.FirstOrDefault()?.TypeSet,
                        SourceType = objectByTableLookup.Key,
                        Value = record["Ссылка"],
                        Type = (tablePartsByTable.FirstOrDefault()?.SendParameterAsText ?? false) ? "" : "LookUp",
                    });
                    conditionParameterCounter++;
                }
                foreach (var tablePart in tablePartsByTable)
                {
                    var tableParentConnectionColumn = tablePart.TableParentConnectionColumn;
                    if (first)
                    {
                        customQuery += $@"ВЫБРАТЬ РАЗРЕШЕННЫЕ {tablePart.TableColumn} как Ссылка, ""{tablePart.Mapping}"" как НазваниеОбъекта";
                        first = false;
                    }
                    else
                    {
                        customQuery += $@"ВЫБРАТЬ {tablePart.TableColumn}, ""{tablePart.Mapping}""";
                    }
                    customQuery += $@" ИЗ {tablePart.TypeGet}.{tablePart.ParentName}.{tablePart.TableName} ГДЕ ";
                    for (int i = 0; i < conditionParameterCounter; i++)
                    {
                        customQuery += $@"{tablePart.TypeGet}.{tablePart.ParentName}.{tablePart.TableName}.{tablePart.TableParentConnectionColumn} = &{objectByTableLookup.Key}{i} ИЛИ ";
                    }
                    customQuery = customQuery.ReplaceLastInstanceOf(" ИЛИ", "");
                    customQuery += $@" UNION ALL ";
                }
            }
            if (string.IsNullOrWhiteSpace(customQuery)) return;
            customQuery = customQuery.ReplaceLastInstanceOf(" UNION ALL ", "");

            var config = new MapingConfig
            {
                Table1C = "Union",
                Method1C = "GetData",
                Column = new List<object> { "Ссылка", "НазваниеОбъекта" }
            };
            config.WhereParametr = new Dictionary<string, object>
            {
                { "Table", config.Table1C },
                { "Top", int.MaxValue.ToString(CultureInfo.InvariantCulture) },
                { "Where", "" },
                { "PagingColumn", "-" },
                { "Query", conditionParameters},
                { "Column", config.Column },
                { "CustomQuery", customQuery }
            };
            Status = "StartRead";
            string json1c = "";
            string jsonBPM = "";
            string BtcMain1CLogin = (string)SysSettings.GetValue(UserConnection, "BtcMain1CLogin");
            string BtcMain1CPass = (string)SysSettings.GetValue(UserConnection, "BtcMain1CPass");

            string res = "";
            try
            {
                using (WebReference_Main1C.WebServiceForBPM service = new WebReference_Main1C.WebServiceForBPM(UserConnection))
                {
                    service.SoapVersion = System.Web.Services.Protocols.SoapProtocolVersion.Soap12;
                    service.Credentials = new System.Net.NetworkCredential(BtcMain1CLogin, BtcMain1CPass);
                    Status = "Before Call";
                    jsonBPM = JsonConvert.SerializeObject(config.WhereParametr, Formatting.Indented);
                    var stopwatch = Stopwatch.StartNew();
                    json1c = service.CallOperation(config.Method1C, jsonBPM);
                    Status = "After Call";
                    byte[] buffer = Convert.FromBase64String(json1c);
                    json1c = Encoding.UTF8.GetString(buffer);
                    //BtcLogHelperBase.AddRecordLog("customQueryjson1c", json1c, UserConnection);
                    if (json1c.Substring(0, 1) != "{")
                    {
                        json1c = json1c.Remove(0, 1);
                    }
                    JObject jO = JObject.Parse(json1c);
                    stopwatch.Stop();
                    var elapsedTime = stopwatch.ElapsedMilliseconds;

                    var arrV = jO.Properties().First().Value.ToArray();

                    //BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, arrV.Length, false, "Запрос в очередь.", UserConnection);

                    var objectsByTableLookupTables =
                        arrV.Where(x => !string.IsNullOrWhiteSpace(x["НазваниеОбъекта"].ToString())).ToLookup(
                            x => x["НазваниеОбъекта"].ToString(),
                            x =>
                            {
                                var dic = x.ToDictionary(
                                    y => ((JProperty)y).Name,
                                    y => ((JProperty)y).Value.ToString()
                                );
                                dic.Remove("НазваниеОбъекта");
                                return dic;
                            }
                    ).ToDictionary(x => x.Key, x => x.GroupBy(y => y["Ссылка"]).Select(y => y.FirstOrDefault())); ;
                    if (isEnabledLogs1C) BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, arrV.Length, false, $"Запрос для таб. частей.", UserConnection);
                    var mappingsList = new Dictionary<string, Dictionary<Guid, IEnumerable<string>>>();
                    foreach (var tableLookup in objectsByTableLookupTables)
                    {
                        mappingsList.Add(tableLookup.Key, BtcIntegrationHelper.GetMappingIdsForReceiving(tableLookup.Key, tableLookup.Value.Select(x => x["Ссылка"]).ToArray(), tableLookup.Value.ToDictionary(x => x["Ссылка"]), UserConnection));
                    }
                    foreach (var mapping in mappingsList)
                    {
                        var results = mapping.Value.Select(x => GetSpecific1CFrom1CV2(x.Key, x.Value.ToArray(), UserConnection)).Select(x => string.IsNullOrWhiteSpace(x) || Guid.TryParse(x, out Guid _)).ToArray();
                        bool skipErrors = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcSkipErrors1C", UserConnection);
                        if (results.Any(x => !x) && !skipErrors) throw new Exception("Queue table request interrupted");
                    }
                    Status = "TableDone";
                }
            }
            catch (Exception ex)
            {
                if (isEnabledLogs1C)
                {
                    BtcLogHelperBase.AddRecordLogEx("Error__PullTableParts", ex, UserConnection);
                    BtcLogHelperBase.AddRecordLog("Error__PullTableParts_json", json1c, jsonBPM, UserConnection);
                }
                throw;
            }
        }

        public static (List<string>, Dictionary<string, object>) Get1CColumnsForConditions(UserConnection UserConnection)
        {
            var conditionEntities = BtcEntityHelperBase.GetEntities(
                    "BtcConditionForIntegrationMapping",
                    new Dictionary<string, object> {
                        { "BtcIntegrationMapping.BtcIsForReceiving", true },
                        { "BtcPurpose", "F86EFA18-CCF8-4896-A00D-B7EF43B4AFCC" }, // Для приема
						{ "BtcType", "BD4A74BC-4F18-4ACF-8179-D678355BE4CD" } // Условие
					},
                    new List<string> { "BtcExternalColumn", "BtcIntegrationMapping" },
                    UserConnection,
                    false,
                    false
                );
            var columns = new List<string>();
            var queryParameters = new Dictionary<string, object>();
            var mappingsRequiringParameters = new HashSet<Guid>();
            foreach (var conditionEntity in conditionEntities)
            {
                var column = conditionEntity.GetTypedColumnValue<string>("BtcExternalColumn");
                if (column.Contains('&'))
                {
                    mappingsRequiringParameters.Add(conditionEntity.GetTypedColumnValue<Guid>("BtcIntegrationMappingId"));
                }
                columns.Add(column);
            }
            if (mappingsRequiringParameters.Count > 0)
            {
                var queryParameterCollection = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingQueryParameter",
                     new Dictionary<string, object> { { "BtcIntegrationMapping", mappingsRequiringParameters.Cast<object>().ToArray() } },
                    new List<string> { "Btc1CType.BtcCode", "Btc1CSource.BtcSource", "Btc1CSource.BtcSourceType" },
                    UserConnection);
                foreach (var queryParameterEntity in queryParameterCollection)
                {
                    var value = BtcIntegrationHelper.ExpandMacro(queryParameterEntity.GetTypedColumnValue<string>("BtcValue"), false);
                    var queryParameter = new ShapingMapingConfig()
                    {
                        // Невідповідність назв за історичними причинами
                        Source = queryParameterEntity.GetTypedColumnValue<string>("Btc1CSource_BtcSourceType"),
                        SourceType = queryParameterEntity.GetTypedColumnValue<string>("Btc1CSource_BtcSource"),
                        Value = value.GetType() == typeof(DateTime) ? ((DateTime)value).ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) : value.ToString(),
                        Type = queryParameterEntity.GetTypedColumnValue<string>("Btc1CType_BtcCode"),
                    };
                    queryParameters.Add(queryParameterEntity.GetTypedColumnValue<string>("Name"), queryParameter);
                }
            }
            return (columns.Distinct().Where(x => !string.IsNullOrWhiteSpace(x)).ToList(), queryParameters);
        }

        public static void PullStocksWithZeroes(BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 NewConfig, MapingConfig Config, List<string> Results, JToken[] arrV, string columnsToZeroArgument = "")
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", NewConfig.UserConnection);
            try
            {
                var updatedWarehouses = new List<string>();
                var productLookups = arrV.ToLookup(x => x.Value<string>("Номенклатура"));
                var emptyProducts = ((Dictionary<string, object>)Config
                    .WhereParametr["Query"]).Where(
                        x => new Regex(@"Record[0-9]*|ProcessChildRecordsParentRecord[0-9]*").IsMatch(x.Key)
                        && ((x.Value) as ShapingMapingConfig).SourceType == "Номенклатура"
                    ).Select(x => ((ShapingMapingConfig)x.Value).Value).Distinct().Except(productLookups.Select(x => x.Key));
                var columnsToZero = columnsToZeroArgument.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var productArrV in productLookups)
                {
                    PullProductStocksWithZeroes(productArrV.Key, NewConfig, Config, Results, productArrV, columnsToZero);
                }
                foreach (var emptyProduct in emptyProducts)
                {
                    ZeroProductStocks(emptyProduct, NewConfig, columnsToZero);
                }
            }
            catch (Exception ex)
            {
                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__PullStocksWithZeroes ", ex, NewConfig.UserConnection);
                throw;
            }

        }
        public static void PullProductStocksWithZeroes(string productId1C, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 NewConfig, MapingConfig Config, List<string> Results, IEnumerable<JToken> arrV, string[] columnsToZero)
        {
            var updatedWarehouses = new HashSet<string>();
            foreach (var jToken in arrV)
            {
                string status;
                updatedWarehouses.Add(jToken.Value<string>("Склад"));
                if (Config.WhereParametr.TryGetValue("Page", out object page))
                {
                    status = Config.WhereParametr["Page"].ToString() + "; ";
                }
                else
                {
                    status = "Unpaged; ";
                }
                status = status + jToken.Path + "; ";
                Status += status;
                Results.Add(ProcessRecords.Invoke(Config, NewConfig, jToken, NewConfig.UserConnection));
            }
            ZeroStocks
            (
                new Dictionary<string, object>
                {
                    { "Product.BtcGuid1C", productId1C },
                    { "Warehouse.BtcGuid1C", new RightFilterOperand { ComparisonType = FilterComparisonType.NotEqual, Value = updatedWarehouses.Cast<object>().ToArray() } }
                },
                columnsToZero,
                NewConfig.UserConnection
            );
        }

        public static void ZeroProductStocks(string productId1C, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 NewConfig, string[] columnsToZero)
        {
            ZeroStocks(new Dictionary<string, object> { { "Product.BtcGuid1C", productId1C } }, columnsToZero, NewConfig.UserConnection);
        }

        private static void ZeroStocks(Dictionary<string, object> filters, string[] columnsToZero, UserConnection UserConnection)
        {
            var emptyStockEntities = BtcEntityHelperBase.GetEntities("ProductStockBalance", filters, UserConnection);
            foreach (var emptyStock in emptyStockEntities)
            {
                emptyStock.SetColumnValue("AvailableQuantity", 0);
                emptyStock.SetColumnValue("TotalQuantity", 0);
                emptyStock.SetColumnValue("ReserveQuantity", 0);
                foreach (var column in columnsToZero)
                {
                    emptyStock.SetColumnValue(column, 0);
                }
                emptyStock.Save(false);
            }
        }

        public static void PullStocksWithZeroesAndCharacteristics(BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 NewConfig, MapingConfig Config, List<string> Results, JToken[] arrV, string columnsToZeroArgument = "")
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", NewConfig.UserConnection);
            try
            {
                var updatedWarehouses = new List<string>();
                var productLookups = arrV.ToLookup(x => x.Value<string>("Номенклатура"));
                var columnsToZero = columnsToZeroArgument.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var productArrV in productLookups)
                {
                    PullProductStocksWithZeroesAndCharacteristics(productArrV.Key, NewConfig, Config, Results, productArrV, columnsToZero);
                }
            }
            catch (Exception ex)
            {
                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLogEx("Error__PullStocksWithZeroesAndCharacteristics ", ex, NewConfig.UserConnection);
                throw;
            }

        }
        public static void PullProductStocksWithZeroesAndCharacteristics(string productId1C, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 NewConfig, MapingConfig Config, List<string> Results, IEnumerable<JToken> arrV, string[] columnsToZero)
        {
            var updatedWarehouses = new HashSet<(string, string)>();
            foreach (var jToken in arrV)
            {
                string status;
                updatedWarehouses.Add((jToken.Value<string>("Склад"), jToken.Value<string>("ХарактеристикаНоменклатуры")));
                if (Config.WhereParametr.TryGetValue("Page", out object page))
                {
                    status = Config.WhereParametr["Page"].ToString() + "; ";
                }
                else
                {
                    status = "Unpaged; ";
                }
                status = status + jToken.Path + "; ";
                Status += status;
                Results.Add(ProcessRecords.Invoke(Config, NewConfig, jToken, NewConfig.UserConnection));
            }
            var stockEntities = BtcEntityHelperBase.GetEntities
            (
                "ProductStockBalance",
                new Dictionary<string, object>
                {
                    { "Product.BtcGuid1C", productId1C }
                },
                new List<string>
                {
                    "Warehouse.BtcGuid1C", "BtcProductCharacteristic1C.BtcGuid1C"
                },
                NewConfig.UserConnection
            );
            foreach (var stock in stockEntities)
            {
                if (!updatedWarehouses
                    .Contains((stock.GetTypedColumnValue<string>("Warehouse_BtcGuid1C"), stock.GetTypedColumnValue<string>("BtcProductCharacteristic1C_BtcGuid1C")))
                )
                {
                    stock.SetColumnValue("AvailableQuantity", 0);
                    stock.SetColumnValue("TotalQuantity", 0);
                    stock.SetColumnValue("ReserveQuantity", 0);
                    foreach (var column in columnsToZero)
                    {
                        stock.SetColumnValue(column, 0);
                    }
                    stock.Save(false);
                }
            }
        }
    }

    public class BtcTablePart1C
    {
        public string ParentName { get; set; }
        public string TableName { get; set; }
        public string TableColumn { get; set; }
        public string TableParentConnectionColumn { get; set; }
        public string Mapping { get; set; }
        public bool SendParameterAsText { get; set; }
        public string TypeGet { get; set; }
        public string TypeSet { get; set; }
    }

}