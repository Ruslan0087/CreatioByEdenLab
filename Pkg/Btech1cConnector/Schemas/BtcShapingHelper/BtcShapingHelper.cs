using System;
using System.Collections.Generic;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Newtonsoft.Json;
using System.Linq;
using Btech.Base.Log;
using Btech.Base.Entities;
using Terrasoft.Common;
using System.Globalization;
using System.Diagnostics;
using Terrasoft.Core.DB;
using System.Data;

namespace Btech
{
    public class BtcShapingHelper
    {
        public static readonly Guid ErrorSendingStatusId = new Guid("85fe15f4-6fa4-432d-8b01-db6289092882");
        public static readonly Guid SuccessSendingStatusId = new Guid("bc1c0663-33dc-4585-8d60-d31d7a8ba0ca");
        public static Guid CultureId { get; set; }

        public static string ShapingAccountTo1C(string Id, UserConnection UserConnection)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            string res;
            string jsonBPM = "";
            try
            {
                var CreateRecordStruct = new BtcAddRecordTo1CStructure();
                Dictionary<string, ShapingMapingConfig> MainObj = CreateRecordStruct.GetMapingShaping("Account");

                Dictionary<string, object> DicForInsert = new Dictionary<string, object>();
                Dictionary<string, List<Dictionary<string, ShapingMapingConfig>>> Tables = new Dictionary<string, List<Dictionary<string, ShapingMapingConfig>>>();

                DicForInsert.Add("Table", "Контрагенты");
                DicForInsert.Add("VidDok", "Справочники");
                DicForInsert.Add("BtcGuid1C", "");
                DicForInsert.Add("All", MainObj);

                Guid AccountId = new Guid(Id);
                var AccountEnt = new EntitySchemaQuery(UserConnection.EntitySchemaManager, "Account");
                AccountEnt.AddAllSchemaColumns();
                AccountEnt.UseAdminRights = false;
                AccountEnt.Filters.Add(AccountEnt.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", AccountId));
                var AccountCollection = AccountEnt.GetEntityCollection(UserConnection);
                foreach (Entity Account in AccountCollection)
                {
                    Tables.Clear();
                    DicForInsert["BtcGuid1C"] = Account.GetTypedColumnValue<string>("BtcGuid1C");

                    MainObj["Наименование"].Value = Account.GetTypedColumnValue<string>("Name");
                    MainObj["НаименованиеПолное"].Value = Account.GetTypedColumnValue<string>("AlternativeName");
                    MainObj["Код"].Value = Account.GetTypedColumnValue<string>("Code");
                    jsonBPM = JsonConvert.SerializeObject(DicForInsert, Formatting.Indented);

                    string ResValue = CreateRecordStruct.ShapingRecord(jsonBPM, "Main", UserConnection);
                    string[] Value = ResValue.Split(new char[] { '|' });

                    if (Guid.TryParse(Value[0], out Guid newGuid))
                    {
                        Account.SetColumnValue("BtcGuid1C", newGuid.ToString());
                    }
                    else
                    {
                        if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("ShapingAccountTo1C_Account  ", "Error", ResValue, UserConnection);
                    }
                    Account.Save();
                }
                res = "Отправили успешно";
            }
            catch (Exception ex)
            {
                if (isEnabledLogs1C)
                {
                    BtcLogHelperBase.AddRecordLogEx("ShapingAccountTo1C_Account", ex, UserConnection);
                    BtcLogHelperBase.AddRecordLog("ShapingAccountTo1C_Account  ", jsonBPM, "", UserConnection);
                }
                res = ex.Message + " StackTrace " + ex.StackTrace + " jsonBPM " + jsonBPM;
            }
            return res;
        }

        public static string SetTo1CV2(Guid recordId, Guid MappingId, UserConnection UserConnection = null, Dictionary<string, HashSet<Guid>> visited = null, Dictionary<string, HashSet<Guid>> toRevisit = null, bool useAdminRights = true)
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
            string res;
            string jsonBPM = "";
            if (visited == null)
            {
                visited = new Dictionary<string, HashSet<Guid>>();
            }
            if (toRevisit == null)
            {
                toRevisit = new Dictionary<string, HashSet<Guid>>();
            }
            var certCallback = System.Net.ServicePointManager.ServerCertificateValidationCallback;
            Entity entity = null;
            try
            {
                if (BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIgnoreCertifcateErrors", UserConnection))
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        ((sender, certificate, chain, sslPolicyErrors) => true);
                bool searchFieldChanged = false;
                var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(MappingId, UserConnection);
                var config = BtcIntegrationTo1CConnectorHelper.GetOldSetDataConfig(newConfig);
                var configs = new List<Dictionary<string, object>>();
                ProcessMapping("Id", new Guid[] { recordId }, newConfig, config, configs, UserConnection, visited, toRevisit, out int childCount);
                jsonBPM = JsonConvert.SerializeObject(configs.FirstOrDefault(), Formatting.Indented);
				
                //BtcLogHelperBase.AddRecordLog("Test", jsonBPM, UserConnection);
                if ((bool)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcStopSending"))
                {
                    if (UserConnection.CurrentUser.SysCultureId != oldCulture) UserConnection.CurrentUser.SysCultureId = oldCulture;
                    return "Stopped";
                }
                if (isEnabledLogs1C)
                {
                    if (newConfig.MappingId == new Guid("58945272-fa44-449e-8838-364a57b760ee")) BtcLogHelperBase.AddRecordLog("Contract Test", jsonBPM, UserConnection);
                }
                BtcAddRecordTo1CStructure btcAddRecordTo1CStructure = new BtcAddRecordTo1CStructure();
                var stopwatch = Stopwatch.StartNew();
                string ResValue = btcAddRecordTo1CStructure.ShapingRecord(jsonBPM, "Main", UserConnection);
				BtcLogHelperBase.AddRecordLog("ResValue", ResValue, UserConnection);
                stopwatch.Stop();
                var elapsedTime = stopwatch.ElapsedMilliseconds;
                BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, childCount + 1, true, null, UserConnection);
                string[] Value = ResValue.Split(new char[] { '|' });
                entity = BtcEntityHelperBase.GetEntity(config["TableBPM"].ToString(), recordId, UserConnection);
                entity.UseAdminRights = useAdminRights;
                if ((Value.Length > 1) && Value[1] == "Успешно")
                {
                    CreateSendingTo1CLog(entity, SuccessSendingStatusId, UserConnection);
                    res = Value[0];
                }
                else if (Value.Length == 2)
                {
                    var searchFieldId = Value[0].ToString();
                    var searchFieldSpecification = newConfig.ExternalMap[newConfig.SearchField].FirstOrDefault().Value;
                    if (searchFieldSpecification == null) throw new Exception("Search field specification not found");
                    if (!string.IsNullOrWhiteSpace(searchFieldSpecification.CorrespondingLookup))
                    {
                        var lookupedEntity = BtcEntityHelperBase.GetEntity(searchFieldSpecification.CorrespondingLookup, searchFieldSpecification.LookupIdentificationColumn, searchFieldId, UserConnection);
                        if (lookupedEntity == null) throw new Exception("Corresponding lookup entity not found");
                        searchFieldId = lookupedEntity.GetTypedColumnValue<string>(searchFieldSpecification.LookupValueColumn);
                    }
                    if (searchFieldId != entity.GetTypedColumnValue<string>(newConfig.SearchField))
                    {
                        entity.SetColumnValue(newConfig.SearchField, searchFieldId);
                        searchFieldChanged = true;
                    }
                    res = searchFieldId;
                    CreateSendingTo1CLog(entity, SuccessSendingStatusId, UserConnection);
                }
                else
                {
                    CreateSendingTo1CLog(entity, ErrorSendingStatusId, UserConnection, ResValue + "jsonBPM " + jsonBPM);
                    if (isEnabledLogs1C)
                    {
                        BtcLogHelperBase.AddRecordLog("BtcShapingHelper_SetTo1CV2  ", "Error", ResValue, UserConnection);
                        BtcLogHelperBase.AddRecordLog("BtcShapingHelper_SetTo1CV2  ", jsonBPM, "", UserConnection);
                    }
                    res = "Error: " + ResValue;
                }
                if (searchFieldChanged) entity.Save();
            }
            catch (Exception ex)
            {
                if (entity == null)
                {
                    var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(MappingId, UserConnection);
                    var config = BtcIntegrationTo1CConnectorHelper.GetOldSetDataConfig(newConfig);
                    entity = BtcEntityHelperBase.GetEntity(config["TableBPM"].ToString(), recordId, UserConnection);
                }
                if (entity != null) CreateSendingTo1CLog(entity, ErrorSendingStatusId, UserConnection, ex.Message + " StackTrace " + ex.StackTrace + " jsonBPM " + jsonBPM);
                if (isEnabledLogs1C)
                {
                    BtcLogHelperBase.AddRecordLogEx("BtcShapingHelper_SetTo1CV2", ex, UserConnection);
                    BtcLogHelperBase.AddRecordLog("BtcShapingHelper_SetTo1CV2  ", jsonBPM, "", UserConnection);
                    if (entity == null) BtcLogHelperBase.AddRecordLog("BtcShapingHelper_SetTo1CV2  ", $"Entity {recordId} by mapping {MappingId} not found", "", UserConnection);
                }

                res = "Error: " + ex.Message + " StackTrace " + ex.StackTrace + " jsonBPM " + jsonBPM;
            }
            finally
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback = certCallback;
            }
            if (UserConnection.CurrentUser.SysCultureId != oldCulture) UserConnection.CurrentUser.SysCultureId = oldCulture;
            return res;
        }

        private static void CreateSendingTo1CLog(Entity entity, Guid sendingStatusId, UserConnection UserConnection, string error = "", List<Btc1CEntityWithUpdated> logEntitiesToUpdate = null)
        {
            BtcLogHelperBase.AddRecordLog("CreateSendingTo1CLog", (logEntitiesToUpdate == null).ToString(), UserConnection);
            if (logEntitiesToUpdate == null)
            {
                var logEntity = BtcEntityHelperBase.CreateEntity("BtcErrorQueue1C", UserConnection);
                var name = string.IsNullOrWhiteSpace(entity.PrimaryDisplayColumnValue) ? (entity.Schema.Caption + entity.PrimaryColumnValue) : entity.PrimaryDisplayColumnValue.Substring(0, entity.PrimaryDisplayColumnValue.Length > 250 ? 250 : entity.PrimaryDisplayColumnValue.Length);
                logEntity.SetColumnValue("BtcName", name);
                logEntity.SetColumnValue("BtcEntityCode", entity.SchemaName);
                logEntity.SetColumnValue("BtcEntityIdentifier", entity.PrimaryColumnValue);
                logEntity.SetColumnValue("BtcStatusId", sendingStatusId);
                logEntity.SetColumnValue("BtcError", error);
                logEntity.SetColumnValue("BtcRecordModifiedById", entity.GetColumnValue("ModifiedById"));
                logEntity.Save(false);
            }
            else
            {
                for (int i = 0; i < logEntitiesToUpdate.Count; i++)
                {
                    var logEntity = logEntitiesToUpdate[i].Entity;
                    if (logEntity.GetTypedColumnValue<string>("BtcEntityCode") == entity.SchemaName && logEntity.GetTypedColumnValue<string>("BtcEntityIdentifier") == entity.PrimaryColumnValue.ToString())
                    {
                        logEntity.SetColumnValue("BtcStatusId", sendingStatusId);
                        logEntity.SetColumnValue("BtcError", error + "\n" + logEntity.GetTypedColumnValue<string>("BtcError"));
                        logEntity.SetColumnValue("BtcResendAttemptsMade", logEntity.GetTypedColumnValue<int>("BtcResendAttemptsMade") + 1);
                        logEntity.Save(false);
                        logEntitiesToUpdate[i].WasUpdated = true;
                    }
                }
            }
        }

        public static Dictionary<Guid, bool> BulkSetTo1CV2(
            Guid[] recordIds,
            Dictionary<Guid, IEnumerable<Guid>> mappings,
            UserConnection UserConnection = null,
            Dictionary<string, HashSet<Guid>> visited = null,
            Dictionary<string, HashSet<Guid>> toRevisit = null,
            List<BtcRecord> entitylessRecords = null,
            List<Btc1CEntityWithUpdated> entitiesToResend = null)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (mappings == null) throw new ArgumentNullException(nameof(mappings));
            if (recordIds == null) throw new ArgumentNullException(nameof(recordIds));
            Guid oldCulture = UserConnection.CurrentUser.SysCultureId;
            var errorList = new Dictionary<Guid, string>();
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
            string jsonBPM = "";
            var res = new Dictionary<Guid, bool>();
            if (visited == null)
            {
                visited = new Dictionary<string, HashSet<Guid>>();
            }
            if (toRevisit == null)
            {
                toRevisit = new Dictionary<string, HashSet<Guid>>();
            }
            var certCallback = System.Net.ServicePointManager.ServerCertificateValidationCallback;
            List<Entity> allEntities = new List<Entity>();
            int valueIndex = 0;
            var generalError = "";
            var sortedConfigs = new List<Dictionary<string, object>>();
            try
            {
                if (BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIgnoreCertifcateErrors", UserConnection))
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        ((sender, certificate, chain, sslPolicyErrors) => true);
                var allChildrenCount = 0;
                var configs = new List<Dictionary<string, object>>();
                var newConfigs = new List<BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2>();
                foreach (var mapping in mappings)
                {
                    if (mapping.Key == Guid.Empty) continue;
                    var newConfig = BtcIntegrationTo1CConnectorHelper.GetConfig(mapping.Key, UserConnection);
                    newConfigs.Add(newConfig);
                    var config = BtcIntegrationTo1CConnectorHelper.GetOldSetDataConfig(newConfig);
                    int childCount = 0;
                    if (recordIds.Length > 0)
                    {
                        allEntities.AddRange(ProcessMapping("Id", mapping.Value, newConfig, config, configs, UserConnection, visited, toRevisit, out childCount));
                        allChildrenCount += childCount;
                    }
                    if (entitylessRecords != null && entitylessRecords.Count > 0)
                    {
                        ProcessEntitylessMapping(entitylessRecords, newConfig, config, configs, visited, toRevisit, UserConnection, out childCount);
                        allChildrenCount += childCount;
                    }
                }
                foreach (var recordId in recordIds)
                {
                    var config = configs.Find(x => new Guid(x["BtcBPMId"].ToString()) == recordId);
                    sortedConfigs.Add(config);
                }
                if (entitylessRecords != null && entitylessRecords.Count > 0)
                {
                    sortedConfigs = sortedConfigs.Concat(configs.Except(sortedConfigs)).ToList();
                }
                configs = sortedConfigs;
                jsonBPM = JsonConvert.SerializeObject(configs, Formatting.Indented);
                string ResValue = "";
                using (WebReference_Main1C.WebServiceForBPM service = new WebReference_Main1C.WebServiceForBPM(UserConnection))
                {
                    string BtcMain1CLogin = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMain1CLogin");
                    string BtcMain1CPass = (string)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcMain1CPass");

                    service.SoapVersion = System.Web.Services.Protocols.SoapProtocolVersion.Soap12;
                    service.Credentials = new System.Net.NetworkCredential(BtcMain1CLogin, BtcMain1CPass);
                    //BtcLogHelperBase.AddRecordLog("Test", jsonBPM, UserConnection);
                    if ((bool)Terrasoft.Core.Configuration.SysSettings.GetValue(UserConnection, "BtcStopSending"))
                    {
                        return new Dictionary<Guid, bool> { { Guid.Empty, false } };
                    }
                    var stopwatch = Stopwatch.StartNew();
                    //BtcLogHelperBase.AddRecordLog(jsonBPM, UserConnection);
                    if (isEnabledLogs1C)
                    {
                        if (newConfigs.Any(x => x.MappingId == new Guid("58945272-fa44-449e-8838-364a57b760ee"))) BtcLogHelperBase.AddRecordLog("Contract Test", jsonBPM, UserConnection);
                    }
                    ResValue = service.CallOperation("SetDataInBulk", jsonBPM);
                    stopwatch.Stop();
                    var elapsedTime = stopwatch.ElapsedMilliseconds;
                    BtcLoadLogHelper1C.AddLoadLogRecord(elapsedTime, configs.Count + allChildrenCount, true, null, UserConnection);
                }
                string[] Value = ResValue.Split(new char[] { '†' }, StringSplitOptions.RemoveEmptyEntries);
                var errorsInChildren = false;
                foreach (var subValue in Value)
                {
                    var configByIndex = sortedConfigs[valueIndex];
                    var id = configByIndex["BtcBPMId"].ToString();
                    string[] subValueArray = subValue.Split(new char[] { '|' });
                    if (subValueArray.Length == 1)
                    {
                        if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("BtcShapingHelper_BulkSetTo1CV2  ", "Error", subValueArray[0], UserConnection);
                        errorsInChildren = true;
                        if (Guid.TryParse(id, out Guid oldGuid))
                        {
                            errorList[oldGuid] = subValueArray[0];
                            res[oldGuid] = false;
                        }
                    }
                    else if ((subValueArray.Length > 1) && subValueArray[1] == "Успешно")
                    {
                        res[new Guid(subValueArray[2])] = true;
                    }
                    else if (Guid.TryParse(subValueArray[2], out Guid newGuid))
                    {
                        if (entitylessRecords == null || !entitylessRecords.Any(x => x.GetTypedColumnValue<Guid>("Id") == newGuid))
                        {
                            var config = configs.Find(x => x["BtcBPMId"].ToString() == subValueArray[2]);
                            if (config == null)
                            {
                                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("BtcShapingHelper_BulkSetTo1CV2  ", subValue, "", UserConnection);
                                throw new Exception("Returned Creatio Id is not found.");
                            }
                            var entity = BtcEntityHelperBase.GetEntity(config["TableBPM"].ToString(), new Guid(subValueArray[2]), UserConnection);
                            var searchFieldId = subValueArray[0].ToString();
                            var newConfig = newConfigs.Find(x => x.MappingId == (Guid)config["NewConfigId"]);
                            var searchFieldName = config["SearchField"].ToString();
                            var searchFieldSpecification = newConfig.ExternalMap[searchFieldName].FirstOrDefault().Value;
                            if (searchFieldSpecification == null) throw new Exception("Search field specification not found");
                            if (!string.IsNullOrWhiteSpace(searchFieldSpecification.CorrespondingLookup))
                            {
                                var lookupedEntity = BtcEntityHelperBase.GetEntity(searchFieldSpecification.CorrespondingLookup, searchFieldSpecification.LookupIdentificationColumn, searchFieldId, UserConnection);
                                if (lookupedEntity == null) throw new Exception("Corresponding lookup entity not found");
                                searchFieldId = lookupedEntity.GetTypedColumnValue<string>(!string.IsNullOrWhiteSpace(searchFieldSpecification.LookupValueColumn) ? searchFieldSpecification.LookupValueColumn : "Id");
                            }
                            if (searchFieldId != entity.GetTypedColumnValue<string>(searchFieldName))
                            {
                                entity.SetColumnValue(searchFieldName, searchFieldId);
                                entity.Save();
                            }
                            //ProcessChildRecords();
                        }
                        res[new Guid(subValueArray[2])] = true;
                    }
                    else
                    {
                        if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("BtcShapingHelper_BulkSetTo1CV2  ", "Error", ResValue, UserConnection);
                        errorsInChildren = true;
                        if (Guid.TryParse(id, out Guid oldGuid))
                        {
                            errorList[oldGuid] = ResValue;
                            res[oldGuid] = false;
                        }
                    }
                    valueIndex++;
                }
                if (isEnabledLogs1C)
                {
                    if (errorsInChildren) BtcLogHelperBase.AddRecordLog("BtcShapingHelper_BulkSetTo1CV2  ", "Error", jsonBPM, "", UserConnection);
                }
            }
            catch (Exception ex)
            {
                if (isEnabledLogs1C)
                {
                    BtcLogHelperBase.AddRecordLogEx("BtcShapingHelper_BulkSetTo1CV2", ex, UserConnection);
                    BtcLogHelperBase.AddRecordLog("BtcShapingHelper_BulkSetTo1CV2  ", jsonBPM, "", UserConnection);
                }
                generalError = ex.Message + " StackTrace " + ex.StackTrace + " jsonBPM " + jsonBPM;
            }
            finally
            {
                if (UserConnection.CurrentUser.SysCultureId != oldCulture) UserConnection.CurrentUser.SysCultureId = oldCulture;
                System.Net.ServicePointManager.ServerCertificateValidationCallback = certCallback;
            }
            var allEntitiesLookup = allEntities.ToLookup(x => x.PrimaryColumnValue);
            foreach (var result in res)
            {

                if (allEntitiesLookup.Contains(result.Key))
                {
                    foreach (var entity in allEntitiesLookup[result.Key])
                    {
                        if (result.Value)
                        {
                            CreateSendingTo1CLog(entity, SuccessSendingStatusId, UserConnection, "", entitiesToResend);
                        }
                        else
                        {
                            if (!errorList.TryGetValue(result.Key, out string error))
                            {
                                error = "Unknown error";
                            }
                            CreateSendingTo1CLog(entity, ErrorSendingStatusId, UserConnection, error, entitiesToResend);
                        }

                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(generalError))
            {
                for (; valueIndex < sortedConfigs.Count; valueIndex++)
                {
                    var configByIndex = sortedConfigs[valueIndex];
                    var id = configByIndex["BtcBPMId"].ToString();
                    if (Guid.TryParse(id, out Guid idGuid))
                    {
                        if (allEntitiesLookup.Contains(idGuid))
                        {
                            foreach (var entity in allEntitiesLookup[idGuid])
                            {
                                CreateSendingTo1CLog(entity, ErrorSendingStatusId, UserConnection, generalError, entitiesToResend);
                            }
                        }

                    }
                }
            }
            return res;
        }


        public static List<Entity> ProcessMapping(string SearchColumn, IEnumerable<Guid> recordIds, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 newConfig, Dictionary<string, object> oldConfig, List<Dictionary<string, object>> configs, UserConnection UserConnection, Dictionary<string, HashSet<Guid>> visited, Dictionary<string, HashSet<Guid>> toRevisit, out int childCount)
        {
            if (SearchColumn == null) throw new ArgumentNullException(nameof(SearchColumn));
            if (recordIds == null) throw new ArgumentNullException(nameof(recordIds));
            if (newConfig == null) throw new ArgumentNullException(nameof(newConfig));
            if (oldConfig == null) throw new ArgumentNullException(nameof(oldConfig));
            if (configs == null) throw new ArgumentNullException(nameof(configs));
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (visited == null) throw new ArgumentNullException(nameof(visited));
            childCount = 0;
            var idlessSearchColumn = "";
            if (SearchColumn != "Id" && SearchColumn.EndsWith("Id", StringComparison.InvariantCulture))
            {
                idlessSearchColumn = SearchColumn.Substring(0, SearchColumn.Length - 2);
            }
            else idlessSearchColumn = SearchColumn;
            var joinedColumns =
                newConfig.ExternalMap.Select(x => x.Value.FirstOrDefault().Value)
                                     .Where(x => x != null && x.PathToLocalColumn.Contains("."))
                                     .Select
                                     (
                                        x => x.PathToLocalColumn != "Id" && x.PathToLocalColumn.EndsWith("Id", StringComparison.InvariantCulture) ? x.PathToLocalColumn.Substring(0, x.PathToLocalColumn.Length - 2) : x.PathToLocalColumn
                                     ).ToList();
            var entitiesCollection = BtcIntegrationHelper.GetEntityListPaged(
                    oldConfig["TableBPM"].ToString(),
                    new Dictionary<string, object> { { idlessSearchColumn, recordIds.Select(x => x.ToString()).Cast<object>().ToArray() } },
                    joinedColumns,
                    UserConnection
                );
            if (!visited.ContainsKey(oldConfig["TableBPM"].ToString()))
            {
                visited[oldConfig["TableBPM"].ToString()] = new HashSet<Guid>();
            }
            childCount = ProcessMappingRecords(newConfig, oldConfig, configs, entitiesCollection.Select(x => new BtcRecord(x)).ToList(), visited, toRevisit, childCount, UserConnection);
            return entitiesCollection;
        }

        private static int ProcessMappingRecords(BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 newConfig, Dictionary<string, object> oldConfig, List<Dictionary<string, object>> configs, List<BtcRecord> recordsCollection, Dictionary<string, HashSet<Guid>> visited, Dictionary<string, HashSet<Guid>> toRevisit, int childCount, UserConnection UserConnection)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            recordsCollection.Sort((x, y) => (x.GetColumnValue(newConfig.OrderingColumn) as IComparable)?.CompareTo(y.GetColumnValue(newConfig.OrderingColumn)) ?? 0);
            foreach (var record in recordsCollection)
            {
                var createIn1C = string.IsNullOrWhiteSpace(record.GetTypedColumnValue<string>(newConfig.SearchField));
                var localConfig = new Dictionary<string, object>(oldConfig);
                var localConfigData = new Dictionary<string, ShapingMapingConfig>();
                localConfig["All"] = localConfigData;
                string table = oldConfig["TableBPM"].ToString();
                if (!visited.ContainsKey(table))
                {
                    visited[table] = new HashSet<Guid>();
                }
                visited[table].Add(record.GetTypedColumnValue<Guid>("Id"));
                var duplicateColumns = (Dictionary<string, List<ShapingMapingConfig>>)oldConfig["DuplicateColumns"];
                foreach (var dataColumn in (Dictionary<string, ShapingMapingConfig>)oldConfig["All"])
                {
                    var columnSpecification = newConfig.ExternalMap[dataColumn.Value.NameBPM].Find(x => x.Value.PathToColumn == dataColumn.Value.Name1C);
                    if (!createIn1C && columnSpecification.Value.OnlyOnCreate) continue;
                    ShapingMapingConfig localDataColumn;
                    if (duplicateColumns[dataColumn.Value.Name1C].Count == 1)
                    {
                        localDataColumn = new ShapingMapingConfig
                        {
                            NameBPM = dataColumn.Value.NameBPM,
                            Name1C = dataColumn.Value.Name1C,
                            Type = dataColumn.Value.Type,
                            Source = dataColumn.Value.Source,
                            SourceType = dataColumn.Value.SourceType,
                            Value = dataColumn.Value.Value
                        };
                    }
                    else
                    {
                        var neededColumn = duplicateColumns[dataColumn.Value.Name1C].Find(x => !string.IsNullOrWhiteSpace(record.GetTypedColumnValue<string>(x.NameBPM))
                            && record.GetTypedColumnValue<string>(x.NameBPM) != Guid.Empty.ToString());
						
                        if (neededColumn == null) neededColumn = duplicateColumns[dataColumn.Value.Name1C].First();
                        localDataColumn = new ShapingMapingConfig
                        {
                            NameBPM = neededColumn.NameBPM,
                            Name1C = neededColumn.Name1C,
                            Type = neededColumn.Type,
                            Source = neededColumn.Source,
                            SourceType = neededColumn.SourceType,
                            Value = neededColumn.Value
                        };
                    }
                    if (localConfigData.ContainsKey(dataColumn.Key))
                    {
                        if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Duplicate column in mapping  ", dataColumn.Key, "", UserConnection);
                    }
                    else localConfigData.Add(dataColumn.Key, localDataColumn);
                    ProcessDataColumn(dataColumn.Value, localDataColumn, newConfig, record, visited, toRevisit, UserConnection, columnSpecification.Value);
                }
                if (BtcSysSettingsHelper.SysSettingExists("BtcUseModifiedOnForSending1C", UserConnection) && BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcUseModifiedOnForSending1C", UserConnection))
                {
                    var modOn = record.GetTypedColumnValue<DateTime>("ModifiedOn");
                    var modOnConfig = new ShapingMapingConfig
                    {
                        NameBPM = "_ДатаИзменения",
                        Name1C = "_ДатаИзменения",
                        Type = "Дата",
                    };
                    if (modOn != DateTime.MinValue) modOnConfig.Value = modOn.ToString("yyyyMMddHHmmss");
                    localConfigData.Add("_ДатаИзменения", modOnConfig);
                }
                var childrenColumn = new ShapingMapingConfig
                {
                    NameBPM = "_",
                    Name1C = "_",
                    Type = "Children"
                };
                localConfigData.Add("Дочерние", childrenColumn);
                childCount += ProcessChildren(
                    record,
                    oldConfig["Children"] as List<(BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 newConfig, Dictionary<string, object> oldConfig)>,
                    childrenColumn,
                    localConfig,
                    visited,
                    toRevisit,
                    UserConnection
                );
                localConfig["BtcGuid1C"] = (localConfig["All"] as Dictionary<string, ShapingMapingConfig>)[newConfig.ExternalSearchField].Value;
                localConfig["BtcBPMId"] = record.GetTypedColumnValue<Guid>("Id");
                localConfig.Remove("Children");
                configs.Add(localConfig);
            }
            return childCount;
        }

        public static void ProcessEntitylessMapping(List<BtcRecord> records, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 newConfig, Dictionary<string, object> oldConfig, List<Dictionary<string, object>> configs, Dictionary<string, HashSet<Guid>> visited, Dictionary<string, HashSet<Guid>> toRevisit, UserConnection UserConnection, out int childCount)
        {
            if (records == null) throw new ArgumentNullException(nameof(records));
            if (newConfig == null) throw new ArgumentNullException(nameof(newConfig));
            if (oldConfig == null) throw new ArgumentNullException(nameof(oldConfig));
            if (configs == null) throw new ArgumentNullException(nameof(configs));
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (visited == null) throw new ArgumentNullException(nameof(visited));
            childCount = 0;
            childCount = ProcessMappingRecords(newConfig, oldConfig, configs, records, visited, toRevisit, childCount, UserConnection);
        }

        public static string SetSpecificChildrenTo1C(Guid recordId, Guid MappingId, string childrenTable, string parentColumn, Dictionary<string, List<(bool isGuid, object value)>> equalsFilters, UserConnection UserConnection = null, Dictionary<string, HashSet<Guid>> visited = null, Dictionary<string, HashSet<Guid>> toRevisit = null, bool useAdminRights = true)
        {
            BtcLogHelperBase.AddRecordLog("recordId", JsonConvert.SerializeObject(recordId), UserConnection);
            BtcLogHelperBase.AddRecordLog("childrenTable", JsonConvert.SerializeObject(childrenTable), UserConnection);
            BtcLogHelperBase.AddRecordLog("parentColumn", JsonConvert.SerializeObject(parentColumn), UserConnection);
            BtcLogHelperBase.AddRecordLog("MappingId", JsonConvert.SerializeObject(MappingId), UserConnection);
            var childrenSelect = new Select(UserConnection).Column(childrenTable, "Id")
                    .From(childrenTable)
                    .Where(parentColumn).IsEqual(Column.Parameter(recordId)) as Select;
            if (equalsFilters != null)
            {
                foreach (var equalsFilter in equalsFilters)
                {
                    if (equalsFilter.Value != null)
                    {
                        foreach (var filterValue in equalsFilter.Value)
                        {
                            object val = filterValue.isGuid ? (object)new Guid(filterValue.value?.ToString()) : filterValue.value;
                            childrenSelect = childrenSelect.And(equalsFilter.Key).IsEqual(Column.Parameter(val)) as Select;
                        }
                    }
                }
            }
            var childrenIds = new HashSet<Guid>();
            using (DBExecutor dbExecutor = UserConnection.EnsureDBConnection())
            {
                using (IDataReader dataReader = childrenSelect.ExecuteReader(dbExecutor))
                {
                    while (dataReader.Read())
                    {
                        childrenIds.Add(dataReader.GetColumnValue<Guid>("Id"));
                    }
                }
            }
            BtcLogHelperBase.AddRecordLog("childrenIds", JsonConvert.SerializeObject(childrenIds), UserConnection);

            return childrenIds.Aggregate("", (_, x) => SetTo1CV2(x, MappingId, UserConnection));
        }


        public static void ProcessDataColumn(ShapingMapingConfig dataColumn, ShapingMapingConfig resultShapingMapingConfig, BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 config, BtcRecord entity, Dictionary<string, HashSet<Guid>> visited, Dictionary<string, HashSet<Guid>> toRevisit, UserConnection UserConnection, ExternalColumnSpecification specification = null)
        {
            bool isEnabledLogs1C = BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcIsEnabledLogs1С", UserConnection);
            if (dataColumn == null) throw new ArgumentNullException(nameof(dataColumn));
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (visited == null) throw new ArgumentNullException(nameof(visited));
            if (toRevisit == null) throw new ArgumentNullException(nameof(toRevisit));
            if (resultShapingMapingConfig == null) throw new ArgumentNullException(nameof(resultShapingMapingConfig));
            if (dataColumn.NameBPM[0] == '_') return;
            string value;
            var columnSpecification = config.ExternalMap[resultShapingMapingConfig.NameBPM].Find(x => x.Value.PathToColumn == resultShapingMapingConfig.Name1C);
            var correspondingLookup = columnSpecification.Value?.CorrespondingLookup;
            if (!string.IsNullOrWhiteSpace(correspondingLookup))
            {
                var lookupId = entity.GetTypedColumnValue<Guid>(resultShapingMapingConfig.NameBPM);
                if (lookupId == Guid.Empty)
                {
                    if (resultShapingMapingConfig.Source == "Справочники" || resultShapingMapingConfig.Source == "Документы") value = lookupId.ToString();
                    else value = null;
                }
                else
                {
                    var lookupEntity = BtcEntityHelperBase.GetEntity(correspondingLookup, lookupId, UserConnection);
                    if (lookupEntity == null)
                    {
                        if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("BtcShapingHelper_ProcessDataColumn  ", JsonConvert.SerializeObject(config.ExternalMap[resultShapingMapingConfig.NameBPM]) + "|||" + lookupId, "", UserConnection);
                        throw new Exception("Lookup id is invalid");
                    }
                    value = lookupEntity.GetTypedColumnValue<string>(columnSpecification.Value.LookupIdentificationColumn);
                    if (string.IsNullOrWhiteSpace(value) && columnSpecification.Value.FallThroughOnSend)
                    {
                        if (!visited.ContainsKey(correspondingLookup) || !visited[correspondingLookup].Contains(lookupId))
                        {
                            if (!visited.ContainsKey(correspondingLookup))
                            {
                                visited[correspondingLookup] = new HashSet<Guid>();
                            }
                            visited[correspondingLookup].Add(lookupId);
                            var mappingId = BtcIntegrationHelper.GetMappingIdsForSending(correspondingLookup, new Guid[] { lookupId }, UserConnection).FirstOrDefault().Key;
                            if (mappingId == Guid.Empty)
                            {
                                if (isEnabledLogs1C) BtcLogHelperBase.AddRecordLog("Mapping for " + correspondingLookup + " with Id " + lookupId + " is not found", UserConnection);
                            }
                            else
                            {
                                //BtcLogHelperBase.AddRecordLog(correspondingLookup, lookupId.ToString(), mappingId.ToString(), JsonConvert.SerializeObject(visited), UserConnection);
                                value = SetTo1CV2(lookupId, mappingId, UserConnection, visited, toRevisit);
                            }
                        }
                        else
                        {
                            if (!toRevisit.ContainsKey(entity.SchemaName))
                            {
                                toRevisit[entity.SchemaName] = new HashSet<Guid>();
                            }
                            toRevisit[entity.SchemaName].Add(entity.GetTypedColumnValue<Guid>("Id"));
                        }
                    }

                }
            }
            else
            {
                value = Get1CStringRepresentation(resultShapingMapingConfig.NameBPM, entity, specification);
            }
            if (value != null && columnSpecification.Value.ValueReplacements.ContainsKey(value) && columnSpecification.Value.ValueReplacements[value].IsForSending)
            {
                value = columnSpecification.Value.ValueReplacements[value].Value;
            }

            resultShapingMapingConfig.Value = value;
        }

        private static string Get1CStringRepresentation(string name, BtcRecord record, ExternalColumnSpecification specification)
        {
            if (record.Schema.Columns.GetByName(name).DataValueType.IsDateTime)
            {
                var dateTimeValue = record.GetTypedColumnValue<DateTime>(name);
                return dateTimeValue.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            }
            else if (specification.DecimalSeparator != null)
            {
                NumberFormatInfo nfi = new NumberFormatInfo();
                nfi.NumberDecimalSeparator = (specification.DecimalSeparator ?? ',').ToString();
                return record.GetTypedColumnValue<decimal>(name).ToString(nfi);
            }
            else return record.GetTypedColumnValue<string>(name);
        }

        public static int ProcessChildren(BtcRecord parentRecord, List<(BtcIntegrationTo1CConnectorHelper.MappingConfig1CV2 newConfig, Dictionary<string, object> oldConfig)> configCollection, ShapingMapingConfig resultShapingMapingConfig, Dictionary<string, object> parentConfig, Dictionary<string, HashSet<Guid>> visited, Dictionary<string, HashSet<Guid>> toRevisit, UserConnection UserConnection)
        {
            if (configCollection == null) throw new ArgumentNullException(nameof(configCollection));
            if (parentRecord == null) throw new ArgumentNullException(nameof(parentRecord));
            if (parentConfig == null) throw new ArgumentNullException(nameof(parentConfig));
            if (resultShapingMapingConfig == null) throw new ArgumentNullException(nameof(resultShapingMapingConfig));
            int childCount = 0;
            if (configCollection.Count > 0)
            {
                var parentId = parentRecord.GetTypedColumnValue<Guid>("Id");
                var configs = new List<Dictionary<string, object>>();
                var mappingIds = configCollection.Select(x => x.newConfig.MappingId).Cast<object>().ToArray();
                var mappingConditionEntityCollection = BtcEntityHelperBase.GetEntities(
                    "BtcConditionForIntegrationMapping",
                    new Dictionary<string, object>
                    {
                        { "BtcIntegrationMapping", mappingIds },
                        { "BtcPurpose", "2FDABFBC-F44B-44D6-A6AE-3989C825319D" } // Для отправки
					},
                    new List<string> { "BtcColumn.BtcCode" },
                    UserConnection
                );
                var mappingConditionHierarchyLookup = mappingConditionEntityCollection.ToLookup(x => x.GetTypedColumnValue<Guid>("BtcIntegrationMappingId")).ToDictionary(x => x.Key, x => x.ToLookup(y => y.GetTypedColumnValue<Guid>("BtcParentConditionId")));
                var esqCollection = new Dictionary<Guid, EntitySchemaQuery>();
                //BtcLogHelperBase.AddRecordLog("Test", JsonConvert.SerializeObject(configCollection), UserConnection);
                configCollection = configCollection
                    .Where(
                        x =>
                            !string.IsNullOrWhiteSpace(x.newConfig.ExternalMap[x.newConfig.SearchField].Find(y => y.Value.PathToColumn == x.newConfig.ExternalSearchField).Value.CorrespondingLookup) ||
                            !string.IsNullOrWhiteSpace(parentRecord.GetTypedColumnValue<string>(x.newConfig.SearchField))
                ).ToList();
                //BtcLogHelperBase.AddRecordLog("configCollection", JsonConvert.SerializeObject(configCollection), UserConnection);
                var mappingValues = configCollection.ToDictionary(
                    x => x.newConfig.MappingId,
                    x => new
                    {
                        tableName = x.newConfig.TableBPM,
                        searchField = x.newConfig.SearchField,
                        isLookup = !string.IsNullOrWhiteSpace(x.newConfig.ExternalMap[x.newConfig.SearchField].Find(y => y.Value.PathToColumn == x.newConfig.ExternalSearchField).Value.CorrespondingLookup),
                        potentialRecordIds = BtcIntegrationHelper.GetEntityListPaged(
                            x.newConfig.TableBPM,
                            new Dictionary<string, object>
                            {
                                {
                                    (x.newConfig.SearchField != "Id" && x.newConfig.SearchField.EndsWith("Id", StringComparison.InvariantCulture)) ?
                                        x.newConfig.SearchField.Substring(0, x.newConfig.SearchField.Length - 2) : x.newConfig.SearchField,
                                    !string.IsNullOrWhiteSpace(x.newConfig.ExternalMap[x.newConfig.SearchField].Find(y => y.Value.PathToColumn == x.newConfig.ExternalSearchField).Value.CorrespondingLookup) ? parentId.ToString() : parentRecord.GetTypedColumnValue<string>(x.newConfig.SearchField)
                                }
                            },
                            new List<string>(),
                            UserConnection
                        ).Select(y => y.GetTypedColumnValue<Guid>("Id"))
                    }
                );
                //BtcLogHelperBase.AddRecordLog("mappingValues", JsonConvert.SerializeObject(mappingValues), UserConnection);
                mappingConditionHierarchyLookup = mappingConditionHierarchyLookup.Where(x => mappingValues.ContainsKey(x.Key)).ToDictionary(x => x.Key, x => x.Value);
                mappingConditionHierarchyLookup.ForEach(
                    x =>
                    {
                        var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, mappingValues[x.Key].tableName);
                        var columnCode = mappingValues[x.Key].searchField;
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
                        esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, cleanColumnCode, mappingValues[x.Key].isLookup ? parentId.ToString() : parentRecord.GetTypedColumnValue<string>(columnCode)));
                        esqCollection.Add(x.Key, esq);
                    }
                );
                EntitySchemaQueryFilterCollection mappingFilter;
                foreach (var mappingConditionHierarchy in mappingConditionHierarchyLookup)
                {
                    mappingFilter = new EntitySchemaQueryFilterCollection(esqCollection[mappingConditionHierarchy.Key]);
                    BtcIntegrationHelper.BuildFilterCollection(mappingConditionHierarchy.Value[Guid.Empty], mappingFilter, mappingConditionHierarchy.Value, esqCollection[mappingConditionHierarchy.Key]);
                    esqCollection[mappingConditionHierarchy.Key].Filters.Add(mappingFilter);
                }
                var recordPerMappingCollection = esqCollection.ToDictionary(x => x.Key, x => x.Value.GetEntityCollection(UserConnection)).ToDictionary(x => x.Key, y => y.Value.Select(z => z.GetTypedColumnValue<Guid>("Id")));
                var flatEntitiesPerMappingCollection = recordPerMappingCollection.SelectMany(x => x.Value);
                mappingValues = mappingValues.Where(x => !recordPerMappingCollection.ContainsKey(x.Key)).ToDictionary(x => x.Key, x => x.Value);
                //BtcLogHelperBase.AddRecordLog("recordPerMappingCollection", JsonConvert.SerializeObject(recordPerMappingCollection), UserConnection);
                recordPerMappingCollection = recordPerMappingCollection.Where(x => x.Value.Count() > 0).ToDictionary(x => x.Key, x => x.Value);
                var childrenToClean = new HashSet<string>();
                foreach (var (newChildConfig, oldChildConfig) in configCollection)
                {
                    if (!newChildConfig.IsForSending) continue;
                    int mappingChildCount = 0;
                    if (recordPerMappingCollection.ContainsKey(newChildConfig.MappingId) && recordPerMappingCollection[newChildConfig.MappingId].Any())
                    {
                        ProcessMapping("Id", recordPerMappingCollection[newChildConfig.MappingId], newChildConfig, oldChildConfig, configs, UserConnection, visited, toRevisit, out mappingChildCount);
                    }
                    else if (mappingValues.ContainsKey(newChildConfig.MappingId) && mappingValues[newChildConfig.MappingId].potentialRecordIds.Any())
                    {
                        ProcessMapping("Id", mappingValues[newChildConfig.MappingId].potentialRecordIds, newChildConfig, oldChildConfig, configs, UserConnection, visited, toRevisit, out mappingChildCount);
                        //ProcessMapping(newChildConfig.SearchField, new Guid[] { parentEntity.GetTypedColumnValue<Guid>("Id") }, newChildConfig, oldChildConfig, configs, UserConnection, visited, toRevisit);
                    }
                    if (newChildConfig.DeleteRecordOnSending)
                    {
                        childrenToClean.Add((string)oldChildConfig["Table"]);
                    }
                    childCount++;
                    childCount += mappingChildCount;
                }
                parentConfig["ChildrenToClean"] = childrenToClean;
                configs.ForEach(x => x.Remove("Children"));
                var configsJson = JsonConvert.SerializeObject(configs, Formatting.Indented);
                resultShapingMapingConfig.Value = configsJson;
            }
            else
            {
                resultShapingMapingConfig.Value = "[]";
            }
            return childCount;
        }
    }

    public class Btc1CEntityWithUpdated
    {
        public Entity Entity;
        public bool WasUpdated;
    }
}
