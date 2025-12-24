using System;
using System.Collections.Generic;

using Terrasoft.Common;
using Terrasoft.Core;

using Btech.Base.Entities;
using Btech.Base.Log;
using Newtonsoft.Json.Linq;
using Terrasoft.Core.Entities;
using Newtonsoft.Json;
using System.Reflection;
using System.Linq;
using System.Globalization;

namespace Btech
{

    public class Condition
    {

        public static Dictionary<FilterComparisonType, Func<string, string, bool>> ComparisonOperators { get; } = new Dictionary<FilterComparisonType, Func<string, string, bool>>
        {
            { FilterComparisonType.Equal, (x, y) => x == y },
            { FilterComparisonType.NotEqual, (x, y) => x != y },
            { FilterComparisonType.IsNotNull, (x, _) => !string.IsNullOrWhiteSpace(x)},
            { FilterComparisonType.Contain, (x, y) => x.Contains(y) },
            { FilterComparisonType.NotContain, (x, y) => !x.Contains(y) },
            { FilterComparisonType.StartWith, (x, y) => x.StartsWith(y) },
            { FilterComparisonType.NotStartWith, (x, y) => !x.StartsWith(y) },
            { FilterComparisonType.EndWith, (x, y) => x.EndsWith(y) },
            { FilterComparisonType.NotEndWith, (x, y) => !x.EndsWith(y) }
        };

        public bool IsGroup { get; set; }
        public bool UseOr { get; set; }
        public List<Condition> ChildConditions { get; set; }
        public FilterComparisonType Operator { get; set; }
        public string Column { get; set; }
        public string Value { get; set; }

        public bool Evaluate(Dictionary<string, string> values)
        {
            if (IsGroup)
            {
                if (ChildConditions.Count == 0) return true;
                bool result = false;
                if (UseOr)
                {
                    foreach (var childCondition in ChildConditions)
                    {
                        bool childResult = childCondition.Evaluate(values);
                        result = result || childResult;
                        if (childResult) break;
                    }
                }
                else
                {
                    result = true;
                    foreach (var childCondition in ChildConditions)
                    {
                        result = result && childCondition.Evaluate(values);
                    }
                }
                return result;
            }
            else
            {
                if (Operator == FilterComparisonType.IsNull)
                {
                    if (values == null) return true;
                    return !values.ContainsKey(Column) || string.IsNullOrWhiteSpace(values[Column]);
                }
                else
                {
                    if (values == null) return false;
                    return values.ContainsKey(Column) && ComparisonOperators[Operator](values[Column], Value);
                }
            }
        }
    }


    public class IntegrationClonable
    {
        protected T InternalClone<T>(T newObject, Type type)
        {
            if (type == null) throw new ArgumentNullException(nameof(type));
            foreach (FieldInfo fieldInf in type.GetFields())
            {
                fieldInf.SetValue(newObject, fieldInf.GetValue(this));
            }
            foreach (PropertyInfo propInf in type.GetProperties())
            {
                propInf.SetValue(newObject, propInf.GetValue(this));
            }
            return newObject;
        }
    }

    public interface IIntegrationMappingConfig
    {
        Guid MappingId { get; set; }
        string TableBPM { get; set; }
        string TableExternal { get; set; }
        Dictionary<string, Dictionary<Guid, ExternalColumnSpecification>> ExternalMap { get; set; }
        string SearchField { get; set; }
        string ExternalSearchField { get; set; }
        bool ContainsGroups { get; set; }
        UserConnection UserConnection { get; set; }
        Func<Guid, UserConnection, Type, IIntegrationMappingConfig> GetConfigMethod { get; }
    }

    public class MappingConfigV2 : IIntegrationMappingConfig
    {
        public Guid MappingId { get; set; }
        public string TableBPM { get; set; }
        public string TableExternal { get; set; }
        public Dictionary<string, Dictionary<Guid, ExternalColumnSpecification>> ExternalMap { get; set; }
        public string SearchField { get; set; }
        public string ExternalSearchField { get; set; }
        public string ChildSearchField { get; set; }
        public string ExternalChildSearchField { get; set; }
        public string OrderingColumn { get; set; }
        public string MacrosName { get; set; }
        public string MacrosArguments { get; set; }
        public bool ContainsGroups { get; set; }
        public bool CheckForDuplicatesWithOr { get; set; }
        public bool IsForSending { get; set; }
        public bool DeleteRecordOnSending { get; set; }
        public bool IsForReceiving { get; set; }
        public bool DeleteRecordOnReceiving { get; set; }
        public bool IsChild { get; set; }
        public bool DontCreateNewRecord { get; set; }
        public UserConnection UserConnection { get; set; } = null;
        public List<IIntegrationMappingConfig> ChildConfigs { get; set; }
        public virtual Func<Guid, UserConnection, Type, IIntegrationMappingConfig> GetConfigMethod { get; } = BtcIntegrationHelper.GetConfig;

        public MappingConfigV2() { }

    }

    public class ExternalColumnSpecification : IntegrationClonable
    {
        public bool UseMacros { get; set; }
        public string PathToColumn { get; set; }
        public string CleanPathToColumn { get; set; }
        public string PathToLocalColumn { get; set; }
        public string CleanPathToLocalColumn { get; set; }
        public string MacrosName { get; set; }
        public string MacrosArguments { get; set; }
        public bool CheckForDuplicates { get; set; }
        public string DefaultValue { get; set; }
        public Dictionary<string, ExternalColumnSpecification> RepeatingKeySpecifications { get; set; }
        public string CorrespondingLookup { get; set; }
        public string LookupIdentificationColumn { get; set; }
        public string LookupValueColumn { get; set; }
        public bool FallThroughOnSend { get; set; }
        public bool OnlyOnCreate { get; set; }
        public bool DontSend { get; set; }
        public bool DontReceive { get; set; }
        public string ExternalType { get; set; }
        public Dictionary<string, (string Value, bool IsForSending)> ValueReplacements { get; set; }
        public Guid MappingColumnId { get; set; }
        public char? DecimalSeparator { get; set; }

        public ExternalColumnSpecification(string pathToColumn, bool checkForDuplicates)
        {
            PathToColumn = pathToColumn;
            CleanPathToColumn = pathToColumn;
            CheckForDuplicates = checkForDuplicates;
            UseMacros = false;
        }

        public ExternalColumnSpecification(string pathToColumn, string macroName, string macroArguments, bool checkForDuplicates) : this(pathToColumn, checkForDuplicates)
        {
            MacrosName = macroName;
            MacrosArguments = macroArguments;
            CheckForDuplicates = checkForDuplicates;
            UseMacros = true;
        }

        public T Clone<T>() where T : ExternalColumnSpecification, new()
        {
            var newT = new T();
            Type t = typeof(ExternalColumnSpecification);
            return InternalClone(newT, t);
        }

    }

    public class ExternalColumnObject
    {

        public ExternalColumnSpecification Specification { get; set; }
        public string Value { get; set; }
        public Dictionary<string, string> RepeatingValues { get; set; }
        public ExternalColumnObject(ExternalColumnSpecification specification, string value)
        {
            Specification = specification;
            Value = value;
        }

    }

    public static class BtcIntegrationHelper
    {
        public static Dictionary<Guid, FilterComparisonType> ComparisonOperators { get; } = new Dictionary<Guid, FilterComparisonType>
        {
            { new Guid("BE0C68E5-1AC8-4B62-9560-4F0683CA7FB8"), FilterComparisonType.Greater },
            { new Guid("E446484A-A9DB-497D-A883-A90068744586"), FilterComparisonType.GreaterOrEqual },
            { new Guid("2D06317C-7545-4D82-9D7E-DA4049272A99"), FilterComparisonType.Less },
            { new Guid("F69FBCE1-C5BA-41A0-A4E7-3BA4BDF4C76D"), FilterComparisonType.LessOrEqual },
            { new Guid("6FA8426B-DD02-4B3A-A510-CF469536A6EA"), FilterComparisonType.Equal },
            { new Guid("B423AFD3-E456-49DA-8E79-981DC5811305"), FilterComparisonType.NotEqual },
            { new Guid("0868C0A9-0F5A-4CD5-8268-165B4A8F74C4"), FilterComparisonType.IsNotNull },
            { new Guid("18479294-9AA1-4F97-9107-EE35BC74CC10"), FilterComparisonType.IsNull },
            { new Guid("6D73C979-FDED-4693-818F-6EE6BF0A32C5"), FilterComparisonType.Contain },
            { new Guid("0E1E0F5C-D7E4-4326-9A5B-189BB8918896"), FilterComparisonType.NotContain },
            { new Guid("F9D6DA83-20FA-4FB1-A1C9-D5BB6DC30C00"), FilterComparisonType.StartWith },
            { new Guid("480975CB-EEBC-4699-ACB3-C4DB695979F3"), FilterComparisonType.NotStartWith },
            { new Guid("A282E7D8-1A17-4A06-8518-BFAAF17DD2C4"), FilterComparisonType.EndWith },
            { new Guid("3ED5A295-28EA-4FCF-A4D5-94D8E0CDCFC5"), FilterComparisonType.NotEndWith }
        };

        public static Dictionary<string, Dictionary<(string, string), (Guid, DateTime)>> LookupCache;

        public static MappingConfigV2 GetConfig(Guid MappingId, UserConnection UserConnection, Type configType = null)
        {
            if (configType == null) configType = typeof(MappingConfigV2);
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (!typeof(MappingConfigV2).IsAssignableFrom(configType)) throw new Exception(new LocalizableString(UserConnection.ResourceStorage, "BtcIntegrationHelper", "LocalizableStrings.ConfigMustInheritException.Value"));
            var integrationMappingEntity =
                BtcEntityHelperBase.GetEntity(
                    "BtcIntegrationMapping",
                    MappingId,
                    new List<string>
                    {
                        "BtcIntegrationPrimarySearchField.BtcBPMColumn.BtcCode",
                        "BtcIntegrationPrimarySearchField.BtcPathToExternalColumn",
                        "BtcIntegrationChildSearchField.BtcBPMColumn.BtcCode",
                        "BtcIntegrationChildSearchField.BtcPathToExternalColumn",
                        "BtcOrderingColumn.BtcCode"
                    },
                    UserConnection
            );
            if (integrationMappingEntity == null)
            {
                throw new ArgumentException(new LocalizableString(UserConnection.ResourceStorage, "BtcIntegrationHelper", "LocalizableStrings.MappingIdNotFoundException.Value") + MappingId.ToString(), nameof(MappingId));
            }
            var BPMEntityId = integrationMappingEntity.GetTypedColumnValue<Guid>("BtcBPMEntityId");
            var BPMEntity = BtcEntityHelperBase.GetEntity("BtcIntegrationMappingBPMEntity", "Id", BPMEntityId, UserConnection);
            if (BPMEntity == null)
            {
                throw new Exception(new LocalizableString(UserConnection.ResourceStorage, "BtcIntegrationHelper", "LocalizableStrings.NoEntityException.Value"));
            }
            var tableBPM = BPMEntity.GetTypedColumnValue<string>("BtcCode");
            var tableExternal = integrationMappingEntity.GetTypedColumnValue<string>("BtcExternalEntity");
            var searchField = integrationMappingEntity.GetTypedColumnValue<string>("BtcIntegrationPrimarySearchField_BtcBPMColumn_BtcCode");
            var externalSearchField = integrationMappingEntity.GetTypedColumnValue<string>("BtcIntegrationPrimarySearchField_BtcPathToExternalColumn");
            var childSearchField = integrationMappingEntity.GetTypedColumnValue<string>("BtcIntegrationChildSearchField_BtcBPMColumn_BtcCode");
            var externalChildSearchField = integrationMappingEntity.GetTypedColumnValue<string>("BtcIntegrationChildSearchField_BtcPathToExternalColumn");
            var orderingColumn = integrationMappingEntity.GetTypedColumnValue<string>("BtcOrderingColumn_BtcCode");
            if (string.IsNullOrWhiteSpace(orderingColumn)) orderingColumn = "ModifiedOn";
            var containsGroups = integrationMappingEntity.GetTypedColumnValue<bool>("BtcContainsGroups");
            MappingConfigV2 config = Activator.CreateInstance(configType) as MappingConfigV2;
            config.MappingId = MappingId;
            config.TableBPM = tableBPM;
            config.TableExternal = tableExternal;
            config.UserConnection = UserConnection;
            config.SearchField = searchField;
            config.ExternalSearchField = externalSearchField;
            config.ChildSearchField = childSearchField;
            config.ExternalChildSearchField = externalChildSearchField;
            config.OrderingColumn = orderingColumn;
            config.MacrosName = integrationMappingEntity.GetTypedColumnValue<string>("BtcMacrosName");
            config.MacrosArguments = integrationMappingEntity.GetTypedColumnValue<string>("BtcMacrosArguments");
            config.ContainsGroups = containsGroups;
            config.CheckForDuplicatesWithOr = integrationMappingEntity.GetTypedColumnValue<bool>("BtcIsORDuplicateSearch");
            config.IsForReceiving = integrationMappingEntity.GetTypedColumnValue<bool>("BtcIsForReceiving");
            config.DeleteRecordOnReceiving = integrationMappingEntity.GetTypedColumnValue<bool>("BtcDeleteRecordOnReceiving");
            config.IsForSending = integrationMappingEntity.GetTypedColumnValue<bool>("BtcIsForSending");
            config.DeleteRecordOnSending = integrationMappingEntity.GetTypedColumnValue<bool>("BtcDeleteRecordOnSending");
            config.IsChild = integrationMappingEntity.GetColumnValue("BtcParentMappingId") != null;
            config.DontCreateNewRecord = integrationMappingEntity.GetTypedColumnValue<bool>("BtcDontCreateNewRecords");
            config.ExternalMap = new Dictionary<string, Dictionary<Guid, ExternalColumnSpecification>>();
            config.ChildConfigs = new List<IIntegrationMappingConfig>();
            var columnCollection = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingColumn",
                new Dictionary<string, object> { { "BtcIntegrationMapping", MappingId } },
                new List<string> { "BtcExternalType.BtcCode", "BtcBPMColumn.BtcCode" },
                UserConnection).GroupBy(x => x.GetTypedColumnValue<string>("BtcBPMColumn_BtcCode"));
            //var repeatingColumnCollection = BtcEntityHelperBase.GetEntities("BtcRepeatingIntegrationMappingColumn",
            //new Dictionary<string, object> { { "BtcParentColumn.BtcIntegrationMapping", MappingId } },
            //UserConnection);
            var valueReplacementsCollection = BtcEntityHelperBase.GetEntities("BtcIntegrationValueCorrespondence",
                new Dictionary<string, object> { { "BtcIntegrationMappingColumn.BtcIntegrationMapping", MappingId } },
                new List<string> { "BtcIntegrationMappingColumn.BtcBPMColumn.BtcCode" },
                UserConnection).GroupBy(x => x.GetTypedColumnValue<string>("BtcIntegrationMappingColumn_BtcBPMColumn_BtcCode"));
            var BPMColumnCollection = BtcEntityHelperBase.GetEntities("BtcIntegrationMappingBPMColumn", new Dictionary<string, object> { { "BtcIntegrationMappingBPMEntity", BPMEntityId } }, UserConnection);
            foreach (var columnEntity in columnCollection)
            {
                var columnSpecification = BuildColumnSpecification(
                    columnEntity,
                    valueReplacementsCollection.Find(x => x.Key == columnEntity.Key) ?? Enumerable.Empty<Entity>(),
                    UserConnection
                );
                config.ExternalMap.Add(columnSpecification.Item1, columnSpecification.Item2);
            }
            var childMappingIdsCollection = BtcEntityHelperBase.GetEntities("BtcIntegrationMapping",
                new Dictionary<string, object> { { "BtcParentMapping", MappingId } },
                UserConnection).Select(x => x.GetTypedColumnValue<Guid>("Id"));

            foreach (var childMappingId in childMappingIdsCollection)
            {
                var mappingConfig = config.GetConfigMethod(childMappingId, UserConnection, configType);
                config.ChildConfigs.Add(mappingConfig);
            }
            return config;
        }

        private static (string, Dictionary<Guid, ExternalColumnSpecification>) BuildColumnSpecification(IGrouping<string, Entity> columnEntities, IEnumerable<Entity> valueReplacementsCollection, UserConnection UserConnection)
        {
            var BPMColumnCode = columnEntities.Key;
            string columnCode;
            if (string.IsNullOrWhiteSpace(BPMColumnCode))
            {
                //columnCode = "_" + columnEntity.GetTypedColumnValue<string>("Name");
                columnCode = "_";
            }
            else
            {
                columnCode = BPMColumnCode.Replace(new char[] { '.', ':' }, '_').Remove(new char[] { '[', ']' });
            }
            var externalColumnSpecificationCollection = new Dictionary<Guid, ExternalColumnSpecification>();
            foreach (var column in columnEntities)
            {
                ExternalColumnSpecification externalColumnSpecification;
                if (string.IsNullOrWhiteSpace(column.GetTypedColumnValue<string>("BtcMacrosName")))
                {
                    externalColumnSpecification = new ExternalColumnSpecification(column.GetTypedColumnValue<string>("BtcPathToExternalColumn"), column.GetTypedColumnValue<bool>("BtcCheckForDuplicates"));
                }
                else
                {
                    externalColumnSpecification = new ExternalColumnSpecification(
                        column.GetTypedColumnValue<string>("BtcPathToExternalColumn"),
                        column.GetTypedColumnValue<string>("BtcMacrosName"),
                        column.GetTypedColumnValue<string>("BtcMacrosArguments"),
                        column.GetTypedColumnValue<bool>("BtcCheckForDuplicates"));
                }
                externalColumnSpecification.PathToLocalColumn = BPMColumnCode;
                externalColumnSpecification.CleanPathToLocalColumn = columnCode;
                externalColumnSpecification.OnlyOnCreate = column.GetTypedColumnValue<bool>("BtcUseOnlyOnCreate");
                externalColumnSpecification.DontSend = column.GetTypedColumnValue<bool>("BtcDontSend");
                externalColumnSpecification.DontReceive = column.GetTypedColumnValue<bool>("BtcDontReceive");
                if (!String.IsNullOrWhiteSpace(column.GetTypedColumnValue<string>("BtcDefaultValue")))
                {
                    externalColumnSpecification.DefaultValue = column.GetTypedColumnValue<string>("BtcDefaultValue");
                }
                if (!String.IsNullOrWhiteSpace(column.GetTypedColumnValue<string>("BtcCorrespondingLookup")))
                {
                    externalColumnSpecification.CorrespondingLookup = column.GetTypedColumnValue<string>("BtcCorrespondingLookup");
                    if (!String.IsNullOrWhiteSpace(column.GetTypedColumnValue<string>("BtcLookupIdentificationColumn")))
                    {
                        externalColumnSpecification.LookupIdentificationColumn = column.GetTypedColumnValue<string>("BtcLookupIdentificationColumn");
                    }
                    if (!String.IsNullOrWhiteSpace(column.GetTypedColumnValue<string>("BtcLookupValueColumn")))
                    {
                        externalColumnSpecification.LookupValueColumn = column.GetTypedColumnValue<string>("BtcLookupValueColumn");
                    }
                    externalColumnSpecification.FallThroughOnSend = column.GetTypedColumnValue<bool>("BtcFallThroughOnSending");
                }
                if (!String.IsNullOrWhiteSpace(column.GetTypedColumnValue<string>("BtcExternalType_BtcCode")))
                {
                    externalColumnSpecification.ExternalType = column.GetTypedColumnValue<string>("BtcExternalType_BtcCode");
                }
                externalColumnSpecification.ValueReplacements = new Dictionary<string, (string, bool)>();
                foreach (var columnValueReplacement in valueReplacementsCollection.Where(x => x.GetTypedColumnValue<Guid>("BtcIntegrationMappingColumnId") == column.GetTypedColumnValue<Guid>("Id")))
                {
                    var replacedValue = columnValueReplacement.GetTypedColumnValue<string>("BtcReplacedValue");
                    if (externalColumnSpecification.ValueReplacements.ContainsKey(replacedValue))
                    {
                        throw new Exception(new LocalizableString(UserConnection.ResourceStorage, "BtcIntegrationHelper", "LocalizableStrings.DuplicateInReplacementValuesException.Value"));
                    }
                    externalColumnSpecification.ValueReplacements.Add(replacedValue, (columnValueReplacement.GetTypedColumnValue<string>("BtcReplacingValue"), columnValueReplacement.GetTypedColumnValue<bool>("BtcForSending")));
                }
                if (!String.IsNullOrWhiteSpace(column.GetTypedColumnValue<string>("BtcDecimalSeparator")))
                {
                    externalColumnSpecification.DecimalSeparator = column.GetTypedColumnValue<string>("BtcDecimalSeparator")[0];
                }
                externalColumnSpecificationCollection.Add(column.GetTypedColumnValue<Guid>("Id"), externalColumnSpecification);
            }
            return (columnCode, externalColumnSpecificationCollection);
        }

        public static string AddRecordToBpm(MappingConfigV2 Config, Dictionary<string, ExternalColumnObject> columns, UserConnection UserConnection, Action<Entity> beforeLookupCreation = null)
        {
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            if (UserConnection == null) throw new ArgumentNullException(nameof(UserConnection));
            if (Config == null) throw new ArgumentNullException(nameof(Config));
            bool log = false;
            //if (log) BtcLogHelperBase.AddRecordLog("Start", UserConnection);
            Dictionary<string, string> Lookup = new Dictionary<string, string>();
            Dictionary<string, string> ValueForEntity = new Dictionary<string, string>();
            foreach (var column in columns)
            {
                //if (log) BtcLogHelperBase.AddRecordLog("StartCol", UserConnection);
                if (column.Key == "_") continue;
                string columnValue = "";
                Dictionary<string, string> dicValue = new Dictionary<string, string>();
                bool isDicValue = false;
                if (column.Value.Specification.ValueReplacements.Count > 0)
                {
                    if (column.Value.Specification.ValueReplacements.ContainsKey(column.Value.Value) && !column.Value.Specification.ValueReplacements[column.Value.Value].IsForSending)
                    {
                        column.Value.Value = column.Value.Specification.ValueReplacements[column.Value.Value].Value;
                    }
                }
                //if (log) BtcLogHelperBase.AddRecordLog("AfterReplacement", UserConnection);
                if (!string.IsNullOrWhiteSpace(column.Value.Specification.MacrosName))
                {
                    var macros = column.Value.Specification.MacrosName.Split('.');
                    var macrosMethod = macros[macros.Length - 1];
                    var macrosClass = string.Join(".", macros, 0, macros.Length - 1);
                    Type Class = Type.GetType(macrosClass);
                    MethodInfo info = Class.GetMethod(macrosMethod, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
                    var value = info.Invoke(Class, new object[] { Config, column, column.Value.Specification.MacrosArguments });
                    if (value.GetType() == typeof(Dictionary<string, string>))
                    {
                        dicValue = value as Dictionary<string, string>;
                        isDicValue = true;
                    }
                    else
                    {
                        columnValue = value.ToString();
                    }
                }
                else if (!string.IsNullOrWhiteSpace(column.Value.Specification.CorrespondingLookup) && !string.IsNullOrEmpty(column.Value.Value))
                {

                    //if (log) BtcLogHelperBase.AddRecordLog("StartLookup", UserConnection);
                    Dictionary<string, string> row = new Dictionary<string, string>();
                    var entitySchema = ((EntitySchemaManager)UserConnection.GetSchemaManager("EntitySchemaManager")).FindInstanceByName(column.Value.Specification.CorrespondingLookup);
                    //if (log) BtcLogHelperBase.AddRecordLog("BeforeEntitySchema", UserConnection);
                    if (entitySchema == null) throw new Exception("Incorrect lookup name " + column.Value.Specification.CorrespondingLookup);
                    if (entitySchema.PrimaryDisplayColumn != null && entitySchema.PrimaryDisplayColumn.Name != column.Value.Specification.LookupIdentificationColumn)
                    {
                        //if (log) BtcLogHelperBase.AddRecordLog("StartEntitySchema", UserConnection);
                        string DisplayColumn = entitySchema.PrimaryDisplayColumn.Name;
                        row.Add(DisplayColumn, "Не заполнено в 1С");
                    }
                    row.Add(column.Value.Specification.LookupIdentificationColumn, column.Value.Value);
                    if (!BtcSysSettingsHelper.SysSettingExists("BtcUseLookupCaching", UserConnection) || !BtcSysSettingsHelper.GetSysSettingsValue<bool>("BtcUseLookupCaching", UserConnection))
                    {
                        columnValue = BtcEntityHelperBase.FindRecordOrCreateLookupFast(column.Value.Specification.CorrespondingLookup, column.Value.Specification.LookupIdentificationColumn, row, UserConnection, "");
                        if (!string.IsNullOrWhiteSpace(column.Value.Specification.LookupValueColumn) && columnValue != null)
                        {
                            var lookupEntity = BtcEntityHelperBase.GetEntity(column.Value.Specification.CorrespondingLookup, new Guid(columnValue), UserConnection);
                            columnValue = lookupEntity.GetTypedColumnValue<string>(column.Value.Specification.LookupValueColumn);
                        }
                    }
                    else
                    {
                        if (LookupCache == null) LookupCache = new Dictionary<string, Dictionary<(string, string), (Guid, DateTime)>>();
                        if (!LookupCache.TryGetValue(column.Value.Specification.CorrespondingLookup, out Dictionary<(string, string), (Guid, DateTime)> tableLookupCache))
                        {
                            tableLookupCache = new Dictionary<(string, string), (Guid, DateTime)>();
                            LookupCache[column.Value.Specification.CorrespondingLookup] = tableLookupCache;
                        }
                        if (!tableLookupCache.TryGetValue((column.Value.Specification.LookupIdentificationColumn, column.Value.Value), out (Guid, DateTime) cachedLookup))
                        {
                            columnValue = BtcEntityHelperBase.FindRecordOrCreateLookupFast(column.Value.Specification.CorrespondingLookup, column.Value.Specification.LookupIdentificationColumn, row, UserConnection, "");
                            //if (log) BtcLogHelperBase.AddRecordLog("AfterCreateLookup", UserConnection);
                            tableLookupCache[(column.Value.Specification.LookupIdentificationColumn, column.Value.Value)] = (Guid.Parse(columnValue), DateTime.Now);
                        }
                        else
                        {
                            if ((DateTime.Now - cachedLookup.Item2).TotalHours > 6)
                            {
                                columnValue = BtcEntityHelperBase.FindRecordOrCreateLookupFast(column.Value.Specification.CorrespondingLookup, column.Value.Specification.LookupIdentificationColumn, row, UserConnection, "");
                                //if (log) BtcLogHelperBase.AddRecordLog("AfterCreateLookup", UserConnection);
                                tableLookupCache[(column.Value.Specification.LookupIdentificationColumn, column.Value.Value)] = (Guid.Parse(columnValue), DateTime.Now);
                            }
                            else columnValue = cachedLookup.Item1.ToString();
                        }
                        if (!string.IsNullOrWhiteSpace(column.Value.Specification.LookupValueColumn) && columnValue != null)
                        {
                            var lookupEntity = BtcEntityHelperBase.GetEntity(column.Value.Specification.CorrespondingLookup, new Guid(columnValue), UserConnection);
                            columnValue = lookupEntity.GetTypedColumnValue<string>(column.Value.Specification.LookupValueColumn);
                        }
                    }
                    //if (log) BtcLogHelperBase.AddRecordLog("BeforeCreateLookup", UserConnection);

                    //if (log) BtcLogHelperBase.AddRecordLog("AfterCreateLookupValue", UserConnection);
                }
                else
                {
                    //if (log) BtcLogHelperBase.AddRecordLog("BeforeInstance", UserConnection);
                    var instance = UserConnection.EntitySchemaManager.GetInstanceByName(Config.TableBPM);
                    string columnName;
                    if (column.Key != "Id" && column.Key.EndsWith("Id"))
                    {
                        columnName = column.Key.Substring(0, column.Key.Length - 2);
                    }
                    else
                    {
                        columnName = column.Key;
                    }
                    if (instance.Columns.GetByName(columnName).DataValueType.IsDateTime)
                    {
                        //BtcLogHelperBase.AddRecordLog("BeforeDate", column.Value.Value, UserConnection);
                        DateTime.TryParse(column.Value.Value, out DateTime dateColumnValue);
                        if (dateColumnValue == DateTime.MinValue)
                        {
                            columnValue = null;
                        }
                        else
                        {
                            columnValue = dateColumnValue.ToString();
                        }
                    }
                    else
                    {
                        columnValue = column.Value.Value;
                    }
                }
                //if (log) BtcLogHelperBase.AddRecordLog("AfterInstance", UserConnection);
                if (isDicValue)
                {
                    foreach (var value in dicValue)
                    {
                        ValueForEntity.Add(value.Key, value.Value);
                    }
                }
                else
                {
                    ValueForEntity.Add(column.Key, columnValue);
                }
            }
            //if (log) BtcLogHelperBase.AddRecordLog("BeforeExternalMap", UserConnection);
            foreach (var column in Config.ExternalMap)
            {
                var columnValue = column.Value.FirstOrDefault().Value;
                if (columnValue != null && column.Key != "_" && !columnValue.DontReceive && !string.IsNullOrEmpty(columnValue.DefaultValue) && (!ValueForEntity.ContainsKey(column.Key) || string.IsNullOrEmpty(ValueForEntity[column.Key])))
                {
                    ValueForEntity[column.Key] = columnValue.DefaultValue;
                }
            }
            string Record;
            //if (log) BtcLogHelperBase.AddRecordLog("BeforeDubFields", UserConnection);
            Dictionary<string, ExternalColumnSpecification> duplicationFields;
            if (Config.CheckForDuplicatesWithOr)
            {
                duplicationFields = Config.ExternalMap
                    .ToDictionary(x => x.Key, x => x.Value.Where(y => y.Value.CheckForDuplicates && !string.IsNullOrWhiteSpace(ValueForEntity[x.Key])).FirstOrDefault().Value)
                    .Where(x => x.Value != null)
                    .ToDictionary(x => x.Key, x => x.Value);
            }
            else
            {
                duplicationFields =
                    Config.ExternalMap
                        .ToDictionary(x => x.Key, x => x.Value.Where(y => y.Value.CheckForDuplicates).FirstOrDefault().Value)
                        .Where(x => x.Value != null)
                        .ToDictionary(x => x.Key, x => x.Value);
            }


            if (duplicationFields.Count > 0)
            {
                //if (log) BtcLogHelperBase.AddRecordLog("DubFieldsStart", UserConnection);
                Record = BtcEntityHelperBase.CreateOrUpdateRecordV2(Config.TableBPM, "", ValueForEntity, UserConnection, null, new Dictionary<string, object> { { "SearchField", Config.SearchField }, { "HasParent", Config.IsChild } }, null, (SearchField, Table, FieldFromSearch, row, userConnection) =>
                {
                    var filters = new Dictionary<string, object>();
                    var instance = UserConnection.EntitySchemaManager.GetInstanceByName(Table);
                    var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, Table);
                    esq.AddAllSchemaColumns(); //Додати всі стовпці
                    esq.Filters.LogicalOperation = Config.CheckForDuplicatesWithOr ? LogicalOperationStrict.Or : LogicalOperationStrict.And;
                    foreach (var column in duplicationFields)
                    {
                        string columnName;
                        if (column.Key != "Id" && column.Key.EndsWith("Id"))
                        {
                            columnName = column.Key.Substring(0, column.Key.Length - 2);
                        }
                        else
                        {
                            columnName = column.Key;
                        }
                        var rawValue = ValueForEntity[column.Key];
                        object columnValue;
                        var columnType = instance.Columns.GetByName(columnName).DataValueType;
                        if (columnType.IsDateTime)
                        {
                            DateTime.TryParse(rawValue, out DateTime dateColumnValue);
                            if (dateColumnValue == DateTime.MinValue)
                            {
                                columnValue = null;
                            }
                            else
                            {
                                columnValue = dateColumnValue;
                            }
                        }
                        else if (columnType.IsLookup)
                        {
                            if (string.IsNullOrWhiteSpace(rawValue))
                            {
                                columnValue = null;
                            }
                            else
                            {
                                columnValue = rawValue;
                            }
                        }
                        else if (columnType.IsNumeric)
                        {
                            if (string.IsNullOrWhiteSpace(rawValue))
                            {
                                columnValue = 0;
                            }
                            else
                            {
                                columnValue = rawValue;
                            }
                        }
                        else
                        {
                            columnValue = rawValue;
                        }
                        filters.Add(columnName, columnValue);
                    }
                    BtcEntityHelperBase.SetFilters(esq.Filters, filters, esq);
                    var entityCollection = esq.GetEntityCollection(UserConnection);
                    //if (log && entityCollection.FirstOrDefault() != null) BtcLogHelperBase.AddRecordLog("DubFields", Entity.SerializeToJson(entityCollection.FirstOrDefault()), UserConnection);
                    return entityCollection.FirstOrDefault();
                }, "", Config.DontCreateNewRecord, true
                );
                //if (log) BtcLogHelperBase.AddRecordLog("AfterDubFields", UserConnection);
            }
            else
            {
                //if (log) BtcLogHelperBase.AddRecordLog("BeforeNoDubFields", UserConnection);
                var searchField = Config.SearchField;
                searchField = (searchField != "Id" && searchField.EndsWith("Id", StringComparison.InvariantCulture)) ? searchField.Substring(0, searchField.Length - 2) : searchField;
                Record = BtcEntityHelperBase.CreateOrUpdateRecordV2(Config.TableBPM, searchField, ValueForEntity, UserConnection, null, new Dictionary<string, object> { { "HasParent", Config.IsChild } }, null, null, "", Config.DontCreateNewRecord, true);
                //if (log) BtcLogHelperBase.AddRecordLog("BeforeNoDubFields", UserConnection);
            }
            //if (log) BtcLogHelperBase.AddRecordLog("End", UserConnection);
            return Record;
        }

        public static Dictionary<Guid, IEnumerable<Guid>> GetMappingIdsForSending(string entityName, Guid[] recordIds, UserConnection UserConnection)
        {
            if (recordIds == null) throw new ArgumentNullException(nameof(recordIds));
            bool toLog;
            IEnumerable<Guid> conditionlessMappings;
            Dictionary<Guid, ILookup<Guid, Entity>> mappingConditionHierarchyLookup;
            GetSendingMappingsAndConditions(entityName, false, out toLog, out conditionlessMappings, out mappingConditionHierarchyLookup, UserConnection);
            var esqCollection = new Dictionary<Guid, EntitySchemaQuery>();
            mappingConditionHierarchyLookup.ForEach(
                x =>
                {
                    var esq = new EntitySchemaQuery(UserConnection.EntitySchemaManager, entityName);
                    esq.AddAllSchemaColumns();
                    var esqColumns = esq.Columns.ToArray();
                    for (int i = esqColumns.Count() - 1; i >= 0; i--)
                    {
                        var column = esqColumns[i];
                        if (column.Path != "Id")
                        {
                            esq.RemoveColumn(column.Path);
                        }
                    }
                    esq.UseAdminRights = false;
                    esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", recordIds.Cast<object>().ToArray()));
                    esqCollection.Add(x.Key, esq);
                }
            );
            EntitySchemaQueryFilterCollection mappingFilter;
            foreach (var mappingConditionHierarchy in mappingConditionHierarchyLookup)
            {
                mappingFilter = new EntitySchemaQueryFilterCollection(esqCollection[mappingConditionHierarchy.Key]);
                BuildFilterCollection(mappingConditionHierarchy.Value[Guid.Empty], mappingFilter, mappingConditionHierarchy.Value, esqCollection[mappingConditionHierarchy.Key]);
                esqCollection[mappingConditionHierarchy.Key].Filters.Add(mappingFilter);
            }
            var recordPerMappingCollection = esqCollection.ToDictionary(x => x.Key, x => x.Value.GetEntityCollection(UserConnection)).ToDictionary(x => x.Key, y => y.Value.Select(z => z.GetTypedColumnValue<Guid>("Id")));
            recordPerMappingCollection = ProcessSelectedMappingsAndRecords(recordIds, toLog, conditionlessMappings, recordPerMappingCollection, UserConnection);
            return recordPerMappingCollection;
        }

        public static Dictionary<Guid, IEnumerable<string>> GetMappingIdsForSendingForDeletion(string entityName, Dictionary<string, Entity> records, UserConnection UserConnection)
        {
            if (records == null) throw new ArgumentNullException(nameof(records));
            bool toLog;
            IEnumerable<Guid> conditionlessMappings;
            Dictionary<Guid, ILookup<Guid, Entity>> mappingConditionHierarchyLookup;
            GetSendingMappingsAndConditions(entityName, true, out toLog, out conditionlessMappings, out mappingConditionHierarchyLookup, UserConnection);
            var entityDics = records.ToDictionary(x => x.Key, x => GetDictionaryFromEntityAsStrings(x.Value));
            //var mappingConditionHierarchyLookup = mappingConditionEntityCollection.ToLookup(x => x.GetTypedColumnValue<Guid>("BtcIntegrationMappingId")).ToDictionary(x => x.Key, x => x.ToLookup(y => y.GetTypedColumnValue<Guid>("BtcParentConditionId")));
            var dictionaryFilterCollection = new Dictionary<Guid, Condition>();
            Condition mappingFilter;
            foreach (var mappingConditionHierarchy in mappingConditionHierarchyLookup)
            {
                mappingFilter = new Condition()
                {
                    IsGroup = true,
                    ChildConditions = new List<Condition>()
                };
                BuildDictionaryFilterCollection(mappingConditionHierarchy.Value[Guid.Empty], mappingFilter, mappingConditionHierarchy.Value);
                dictionaryFilterCollection[mappingConditionHierarchy.Key] = mappingFilter;
            }
            var recordPerMappingCollection = new Dictionary<Guid, IEnumerable<string>>();
            //BtcLogHelperBase.AddRecordLog("BtcIntegrationHelper_entityDics", JsonConvert.SerializeObject(entityDics), UserConnection);
            //BtcLogHelperBase.AddRecordLog("BtcIntegrationHelper_dictionaryFilterCollection", JsonConvert.SerializeObject(dictionaryFilterCollection), UserConnection);
            foreach (var dictionaryFilter in dictionaryFilterCollection)
            {
                recordPerMappingCollection[dictionaryFilter.Key] = entityDics.Where(x => dictionaryFilter.Value.Evaluate(x.Value)).Select(x => x.Key).ToArray();
            }
            recordPerMappingCollection = ProcessSelectedMappingsAndRecords(records.Keys.ToArray(), toLog, conditionlessMappings, recordPerMappingCollection, UserConnection);

            return recordPerMappingCollection;
        }

        public static Dictionary<string, string> GetDictionaryFromEntityAsStrings(Entity entity)
        {
            return GetDictionaryFromEntity(entity, true).ToDictionary(x => x.Key, x => x.Value?.ToString());
        }

        public static Dictionary<string, object> GetDictionaryFromEntity(Entity entity, bool asStrings)
        {
            //wop
            if (entity is null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            var res = new Dictionary<string, object>();
            foreach (var column in entity.Schema.Columns)
            {
                var name = column.Name;
                if(column.IsLookupType)
                {
                    name = name + "Id";
                }
                if (asStrings)
                {
                    res.Add(name, entity.GetTypedColumnValue<string>(column));
                }
                else res.Add(name, entity.GetColumnValue(column));
            }
            return res;
        }

        private static Dictionary<Guid, IEnumerable<T>> ProcessSelectedMappingsAndRecords<T>(T[] recordIds, bool toLog, IEnumerable<Guid> conditionlessMappings, Dictionary<Guid, IEnumerable<T>> recordPerMappingCollection, UserConnection UserConnection)
        {
            var flatEntitiesPerMappingCollection = recordPerMappingCollection.SelectMany(x => x.Value);
            if (recordIds.Length != flatEntitiesPerMappingCollection.Count())
            {
                if (recordIds.Length < flatEntitiesPerMappingCollection.Count())
                {
                    throw new Exception(new LocalizableString(UserConnection.ResourceStorage, "BtcIntegrationHelper", "LocalizableStrings.ConditionIntersectException.Value"));
                }
                var conditionlessRecords = recordIds.Except(flatEntitiesPerMappingCollection);
                if (toLog && !conditionlessMappings.Any())
                {
                    string exceptionText = "Не найден мапинг для некоторых записей.";
                    conditionlessRecords.ForEach(x => exceptionText += "\n " + x.ToString());
                    BtcLogHelperBase.AddRecordLog("GetMappingIdsForSending", exceptionText, UserConnection);
                }
                else
                {
                    var conditionlessMapping = conditionlessMappings.FirstOrDefault();
                    if (conditionlessMapping != Guid.Empty) recordPerMappingCollection.Add(conditionlessMapping, conditionlessRecords.ToList());
                }
            }
            recordPerMappingCollection = recordPerMappingCollection.Where(x => x.Value.Any()).ToDictionary(x => x.Key, x => x.Value);
            return recordPerMappingCollection;
        }

        private static void GetSendingMappingsAndConditions(string entityName, bool forDeletion, out bool toLog, out IEnumerable<Guid> conditionlessMappings, out Dictionary<Guid, ILookup<Guid, Entity>> mappingConditionHierarchyLookup, UserConnection UserConnection)
        {
            if (string.IsNullOrWhiteSpace(entityName)) throw new ArgumentNullOrEmptyException(nameof(entityName));
            var mappingConditionEntityCollectionFilters = new Dictionary<string, object>
                {
                    { "BtcIntegrationMapping.BtcBPMEntity.BtcCode", entityName },
                    { "BtcIntegrationMapping.BtcParentMapping", null },
                    { "BtcIntegrationMapping.BtcIsForSending", true },
                    { "BtcPurpose", "2FDABFBC-F44B-44D6-A6AE-3989C825319D" } // Для отправки
				};
            if (forDeletion) mappingConditionEntityCollectionFilters.Add("BtcIntegrationMapping.BtcSetDeletedIn1C", true);
            var mappingConditionEntityCollection = BtcEntityHelperBase.GetEntities(
                "BtcConditionForIntegrationMapping",
                mappingConditionEntityCollectionFilters,
                new List<string> { "BtcColumn.BtcCode", "BtcIntegrationMapping.BtcBPMEntity.BtcLogNoMappingOnSending" },
                UserConnection
            );
            var conditionlessMappingsEntityCollectionFilters = new Dictionary<string, object> { { "BtcBPMEntity.BtcCode", entityName }, { "BtcIsForSending", true }, { "BtcParentMapping", null } };
            if (forDeletion) conditionlessMappingsEntityCollectionFilters.Add("BtcSetDeletedIn1C", true);
            var conditionlessMappingsEntityCollection = BtcEntityHelperBase.GetEntities(
                 "BtcIntegrationMapping",
                 conditionlessMappingsEntityCollectionFilters,
                new List<string> { "BtcBPMEntity.BtcLogNoMappingOnSending" },
                UserConnection
            );
            toLog = mappingConditionEntityCollection.FirstOrDefault()?.GetTypedColumnValue<bool>("BtcIntegrationMapping_BtcBPMEntity_BtcLogNoMappingOnSending")
                ?? conditionlessMappingsEntityCollection.FirstOrDefault()?.GetTypedColumnValue<bool>("BtcBPMEntity_BtcLogNoMappingOnSending")
                ?? true;
            conditionlessMappings = conditionlessMappingsEntityCollection.Select(x => x.GetTypedColumnValue<Guid>("Id"))
                .Where(
                conditionlessMappingItem =>
                !mappingConditionEntityCollection.Any(mappingCondition => mappingCondition.GetTypedColumnValue<Guid>("BtcIntegrationMappingId") == conditionlessMappingItem)
                );
            if (conditionlessMappings.Count() > 1)
            {
                throw new Exception(new LocalizableString(UserConnection.ResourceStorage, "BtcIntegrationHelper", "LocalizableStrings.MoreThenOneDefaultMappingException.Value"));
            }
            mappingConditionHierarchyLookup = mappingConditionEntityCollection.ToLookup(x => x.GetTypedColumnValue<Guid>("BtcIntegrationMappingId")).ToDictionary(x => x.Key, x => x.ToLookup(y => y.GetTypedColumnValue<Guid>("BtcParentConditionId")));
        }

        public static Dictionary<Guid, IEnumerable<string>> GetMappingIdsForReceiving(string externalEntityName, string[] recordIds, Dictionary<string, Dictionary<string, string>> values, UserConnection UserConnection)
        {
            if (recordIds == null) throw new ArgumentNullException(nameof(recordIds));
            if (string.IsNullOrWhiteSpace(externalEntityName)) throw new ArgumentNullOrEmptyException(nameof(externalEntityName));
            var mappingConditionEntityCollection = BtcEntityHelperBase.GetEntities(
                "BtcConditionForIntegrationMapping",
                new Dictionary<string, object>
                {
                    { "BtcIntegrationMapping.BtcExternalEntity", externalEntityName },
                    { "BtcIntegrationMapping.BtcParentMapping", null },
                    { "BtcIntegrationMapping.BtcIsForReceiving", true },
                    { "BtcPurpose", "F86EFA18-CCF8-4896-A00D-B7EF43B4AFCC" } // Для приема
				},
                new List<string> { "BtcColumn.BtcCode" },
                UserConnection
            );
            var conditionlessMappings =
                 BtcEntityHelperBase.GetEntities(
                     "BtcIntegrationMapping",
                     new Dictionary<string, object> { { "BtcExternalEntity", externalEntityName }, { "BtcIsForReceiving", true }, { "BtcParentMapping", null } }, UserConnection)
                     .Select(x => x.GetTypedColumnValue<Guid>("Id"))
                     .Where(conditionlessMappingItem => !mappingConditionEntityCollection.Any(mappingCondition => mappingCondition.GetTypedColumnValue<Guid>("BtcIntegrationMappingId") == conditionlessMappingItem));
            if (conditionlessMappings.Count() > 1)
            {
                throw new Exception(new LocalizableString(UserConnection.ResourceStorage, "BtcIntegrationHelper", "LocalizableStrings.MoreThenOneDefaultMappingException.Value"));
            }
            var mappingConditionHierarchyLookup = mappingConditionEntityCollection.ToLookup(x => x.GetTypedColumnValue<Guid>("BtcIntegrationMappingId")).ToDictionary(x => x.Key, x => x.ToLookup(y => y.GetTypedColumnValue<Guid>("BtcParentConditionId")));
            var dictionaryFilterCollection = new Dictionary<Guid, Condition>();
            Condition mappingFilter;
            foreach (var mappingConditionHierarchy in mappingConditionHierarchyLookup)
            {
                mappingFilter = new Condition()
                {
                    IsGroup = true,
                    ChildConditions = new List<Condition>()
                };
                BuildDictionaryFilterCollection(mappingConditionHierarchy.Value[Guid.Empty], mappingFilter, mappingConditionHierarchy.Value);
                dictionaryFilterCollection[mappingConditionHierarchy.Key] = mappingFilter;
            }
            var recordPerMappingCollection = new Dictionary<Guid, IEnumerable<string>>();
            foreach (var dictionaryFilter in dictionaryFilterCollection)
            {
                recordPerMappingCollection[dictionaryFilter.Key] = values.Where(x => dictionaryFilter.Value.Evaluate(x.Value)).Select(x => x.Key).ToArray();
            }
            var flatEntitiesPerMappingCollection = recordPerMappingCollection.SelectMany(x => x.Value);
            if (recordIds.Length != flatEntitiesPerMappingCollection.Count())
            {
                if (recordIds.Length < flatEntitiesPerMappingCollection.Count())
                {
                    throw new Exception(new LocalizableString(UserConnection.ResourceStorage, "BtcIntegrationHelper", "LocalizableStrings.MoreThenOneDefaultMappingException.Value"));
                }
                var conditionlessRecords = recordIds.Except(flatEntitiesPerMappingCollection);
                if (conditionlessMappings.Count() == 0)
                {
                    string exceptionText = "Не найден мапинг для некоторых записей.";
                    conditionlessRecords.ForEach(x => exceptionText += "\n " + x.ToString());
                    BtcLogHelperBase.AddRecordLog("GetMappingIdsForReceiving", exceptionText, UserConnection);
                }
                else
                {
                    var conditionlessMapping = conditionlessMappings.FirstOrDefault();
                    if (conditionlessMapping != Guid.Empty) recordPerMappingCollection.Add(conditionlessMapping, conditionlessRecords.ToList());
                }
            }
            recordPerMappingCollection = recordPerMappingCollection.Where(x => x.Value.Count() > 0).ToDictionary(x => x.Key, x => x.Value);
            return recordPerMappingCollection;
        }


        public static EntitySchemaQueryFilterCollection BuildFilterCollection(IEnumerable<Entity> mappingConditionCollection, EntitySchemaQueryFilterCollection filterCollection, ILookup<Guid, Entity> mappingConditionHierarchy, EntitySchemaQuery esq)
        {
            return BuildFilterCollection(mappingConditionCollection.Select(x => new BtcRecord(x)), filterCollection, mappingConditionHierarchy.SelectMany(x => x.Select(y => (x.Key, new BtcRecord(y)))).ToLookup(x => x.Key, x => x.Item2), esq);
        }


        public static EntitySchemaQueryFilterCollection BuildFilterCollection(IEnumerable<BtcRecord> mappingConditionCollection, EntitySchemaQueryFilterCollection filterCollection, ILookup<Guid, BtcRecord> mappingConditionHierarchy, EntitySchemaQuery esq)
        {
            if (mappingConditionCollection == null) throw new ArgumentNullException(nameof(mappingConditionCollection));
            if (filterCollection == null) throw new ArgumentNullException(nameof(filterCollection));
            if (mappingConditionHierarchy == null) throw new ArgumentNullException(nameof(mappingConditionHierarchy));
            if (esq == null) throw new ArgumentNullException(nameof(esq));
            //if (string.IsNullOrWhiteSpace(entityName)) throw new ArgumentNullOrEmptyException(nameof(entityName));
            foreach (var mappingCondition in mappingConditionCollection)
            {
                if (mappingCondition.GetTypedColumnValue<Guid>("BtcTypeId") == new Guid("0a3d9fe7-c1d4-4f6d-9a9b-5b64a2df9264")) // Группа условий
                {
                    var filterGroup = new EntitySchemaQueryFilterCollection(esq);
                    if (mappingCondition.GetTypedColumnValue<bool>("BtcUseOr"))
                    {
                        filterGroup.LogicalOperation = LogicalOperationStrict.Or;
                    }
                    BuildFilterCollection(mappingConditionHierarchy[mappingCondition.GetTypedColumnValue<Guid>("Id")], filterGroup, mappingConditionHierarchy, esq);
                    filterCollection.Add(filterGroup);
                }
                else
                {
                    var comparisonOperator = mappingCondition.GetTypedColumnValue<Guid>("BtcOperatorId");
                    var filterComparisonOperator = ComparisonOperators[comparisonOperator];
                    var columnCode = mappingCondition.GetTypedColumnValue<string>("BtcColumn_BtcCode");
                    if (columnCode != "Id" && columnCode.EndsWith("Id"))
                    {
                        columnCode = columnCode.Substring(0, columnCode.Length - 2);
                    }
                    IEntitySchemaQueryFilterItem filter;
                    if (filterComparisonOperator == FilterComparisonType.IsNull)
                    {
                        /*var filterGroup = new EntitySchemaQueryFilterCollection(esq);
						filterGroup.LogicalOperation = LogicalOperationStrict.Or;
						filter = esq.CreateIsNullFilter(columnCode);
						filterGroup.Add(filter);
						filter = esq.CreateFilterWithParameters(FilterComparisonType.Equal, columnCode, "");
						filterGroup.Add(filter);
						filterCollection.Add(filterGroup);*/
                        filter = esq.CreateIsNullFilter(columnCode);
                    }
                    else if (filterComparisonOperator == FilterComparisonType.IsNotNull)
                    {
                        /*var filterGroup = new EntitySchemaQueryFilterCollection(esq);
						filter = esq.CreateIsNotNullFilter(columnCode);
						filterGroup.Add(filter);
						filter = esq.CreateFilterWithParameters(FilterComparisonType.NotEqual, columnCode, "");
						filterGroup.Add(filter);
						filterCollection.Add(filterGroup);*/
                        filter = esq.CreateIsNotNullFilter(columnCode);
                    }
                    else
                    {
                        filter = esq.CreateFilterWithParameters(filterComparisonOperator, columnCode, ExpandMacro(mappingCondition.GetColumnValue("BtcValue"), false));
                    }
                    filterCollection.Add(filter);
                }
            }
            return filterCollection;
        }

        public static Condition BuildDictionaryFilterCollection(IEnumerable<Entity> mappingConditionCollection, Condition filterCollection, ILookup<Guid, Entity> mappingConditionHierarchy)
        {
            if (mappingConditionCollection == null) throw new ArgumentNullException(nameof(mappingConditionCollection));
            if (filterCollection == null) throw new ArgumentNullException(nameof(filterCollection));
            if (mappingConditionHierarchy == null) throw new ArgumentNullException(nameof(mappingConditionHierarchy));
            foreach (var mappingCondition in mappingConditionCollection)
            {
                if (mappingCondition.GetTypedColumnValue<Guid>("BtcTypeId") == new Guid("0a3d9fe7-c1d4-4f6d-9a9b-5b64a2df9264")) // Группа условий
                {
                    var filterGroup = new Condition
                    {
                        IsGroup = true,
                        UseOr = mappingCondition.GetTypedColumnValue<bool>("BtcUseOr"),
                        ChildConditions = new List<Condition>()
                    };
                    BuildDictionaryFilterCollection(mappingConditionHierarchy[mappingCondition.GetTypedColumnValue<Guid>("Id")], filterGroup, mappingConditionHierarchy);
                    filterCollection.ChildConditions.Add(filterGroup);
                }
                else
                {
                    var comparisonOperator = mappingCondition.GetTypedColumnValue<Guid>("BtcOperatorId");
                    var comparisonPurpose = mappingCondition.GetTypedColumnValue<Guid>("BtcPurposeId");
                    var filterComparisonOperator = ComparisonOperators[comparisonOperator];
                    string externalColumn = "";
                    if (comparisonPurpose == new Guid("f86efa18-ccf8-4896-a00d-b7ef43b4afcc"))/*Для приема*/
                    {
                        externalColumn = mappingCondition.GetTypedColumnValue<string>("BtcExternalColumn");
                    }
                    else if (comparisonPurpose == new Guid("da1c1ce6-ec92-4fa0-a96c-b2c31ba68177")/*Для удаления*/
                        || comparisonPurpose == new Guid("2fdabfbc-f44b-44d6-a6ae-3989c825319d"))/*Для отправки*/
                    {
                        externalColumn = mappingCondition.GetTypedColumnValue<string>("BtcColumn_BtcCode");
                    }

                    var filterGroup = new Condition
                    {
                        IsGroup = false,
                        Column = externalColumn.Substring(externalColumn.LastIndexOf('"') + 1),
                        Operator = filterComparisonOperator,
                        Value = (string)ExpandMacro(mappingCondition.GetTypedColumnValue<string>("BtcValue"), true)
                    };
                    filterCollection.ChildConditions.Add(filterGroup);
                }
            }
            return filterCollection;
        }

        public static object ExpandMacro(object value, bool asString)
        {
            if (value == null) return null;
            var valueAsString = value.ToString();
            if (valueAsString.StartsWith("##DATETIME", StringComparison.InvariantCultureIgnoreCase))
            {
                valueAsString = valueAsString.Substring(11, valueAsString.Length - 12);
                var bracketIndex = valueAsString.IndexOf('(');
                string dateMacro = valueAsString.Substring(0, bracketIndex);
                if (!int.TryParse(valueAsString.Substring(bracketIndex + 1, valueAsString.IndexOf(')') - bracketIndex - 1), out int valueAsInt))
                {
                    valueAsInt = 0;
                }
                if (dateMacro == "THISYEAROFFSET")
                {
                    value = new DateTime(DateTime.Now.Year, 1, 1).AddYears(valueAsInt);
                }
                else if (dateMacro == "THISMONTHOFFSET")
                {
                    value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(valueAsInt);
                }
                else if (dateMacro == "THISDAYOFFSET")
                {
                    value = DateTime.Now.Date.AddDays(valueAsInt);
                }
                else value = DateTime.Parse(valueAsString, CultureInfo.InvariantCulture);
                if (asString) value = ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            }

            return value;
        }

        public static List<Entity> GetEntityListPaged(string entityName, Dictionary<string, object> filters,
                List<string> columns, UserConnection UserConnection, bool useAdminRights = false, bool addAllSchemaColumns = true)
        {
            var pageSize = BtcSysSettingsHelper.GetSysSettingsValue<int>("BtcIntegrationMappingPageSize", UserConnection);
            return BtcEntityHelperBase.GetEntityListPaged(entityName, filters, columns, pageSize, UserConnection, useAdminRights, addAllSchemaColumns);
        }
    }

    public class BtcRecord
    {
        public readonly Dictionary<string, object> columns;
        public readonly Entity entity;
        public readonly bool isEntity;

        public BtcRecord(Dictionary<string, object> record, string schemaName, EntitySchema schema)
        {
            columns = record;
            SchemaName = schemaName;
            Schema = schema;
            isEntity = false;
            if (!record.ContainsKey("ModifiedOn")) record.Add("ModifiedOn", null);
        }

        public BtcRecord(Entity ent, bool entityless = false)
        {
            if (ent == null) throw new ArgumentNullException(nameof(ent));
            SchemaName = ent.SchemaName;
            Schema = ent.Schema;
            if (!entityless)
            {
                entity = ent;
                isEntity = true;
            }
            else
            {
                var record = BtcIntegrationHelper.GetDictionaryFromEntity(ent, false);
                columns = record;
                isEntity = false;
            }
        }

        public string SchemaName { get; }
        public EntitySchema Schema { get; }

        public T GetTypedColumnValue<T>(string name)
        {
            if (isEntity) return entity.GetTypedColumnValue<T>(name);
            var recordRes = columns[name];
            T res;
            if (recordRes == null && default(T) != null) return default(T);
            if (typeof(T) == typeof(string)) return (T)(object)(recordRes?.ToString() ?? "");
            return (T)columns[name];
        }

        public object GetColumnValue(string name)
        {
            if (isEntity) return entity.GetColumnValue(name);
            return columns[name];
        }
    }

}