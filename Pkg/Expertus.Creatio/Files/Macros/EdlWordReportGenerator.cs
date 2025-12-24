using DocumentFormat.OpenXml.Packaging;
using Edenlab.Creatio.Abstractions;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Expertus.Creatio.Data.PrintForms;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Terrasoft.Common;
using Terrasoft.Common.Json;
using Terrasoft.Configuration;
using Terrasoft.Configuration.ReportService;
using Terrasoft.Configuration.SerializedEsqFilterConvertation;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Factories;
using IAsyncReportGenerator = Expertus.Creatio.Abstractions.Features.PrintForms.IAsyncReportGenerator;

namespace Expertus.Creatio.Macros
{
    public class EdlWordReportGenerator : IReportGenerator, IAsyncReportGenerator
    {
        public ReportData Generate(UserConnection userConnection, ReportGeneratorConfiguration configuration)
        {
            var templateId = configuration.ReportTemplateId;
            var recordId = configuration.RecordId;
            var reportTemplateSettings = GetReportTemplateSettings(userConnection, templateId);
            using (var stream = new MemoryStream())
            {
                stream.Write(reportTemplateSettings.TemplateData, 0, reportTemplateSettings.TemplateData.Length);
                using (var docx = WordprocessingDocument.Open(stream, true))
                {
                    var openXmlUtility = new EdlOpenXmlUtility(userConnection);
                    var captions = openXmlUtility.GetMergeFieldName(docx);
                    var dic = GetEntityValuesByColumnName(userConnection, reportTemplateSettings, recordId, captions);
                    var report = openXmlUtility.GetWordReport(docx, dic);
                    var additionalMacrosUtility = new EdlAdditionalMacrosUtility(userConnection);
                    additionalMacrosUtility.FillAdditionalMacros(report, recordId,
                        reportTemplateSettings.EntitySchemaName, templateId);
                    docx.Close();
                }
                stream.Seek(0, SeekOrigin.Begin);
                return new ReportData
                {
                    Caption = reportTemplateSettings.Caption,
                    Format = "docx",
                    Data = stream.ToArray()
                };
            }
        }

        public async Task<PrintFormData> GenerateAsync(UserConnection userConnection, Guid reportTemplateId, Guid recordId)
        {
            var reportTemplateSettings = GetReportTemplateSettings(userConnection, reportTemplateId);
            using (var stream = new MemoryStream())
            {
                stream.Write(reportTemplateSettings.TemplateData, 0, reportTemplateSettings.TemplateData.Length);
                using (var docx = WordprocessingDocument.Open(stream, true))
                {
                    var openXmlUtility = new EdlOpenXmlUtility(userConnection);
                    var captions = openXmlUtility.GetMergeFieldName(docx);
                    var dic = await GetEntityValuesByColumnNameAsync(userConnection, reportTemplateSettings, recordId, captions);
                    var report = openXmlUtility.GetWordReport(docx, dic);
                    var additionalMacrosUtility = new EdlAdditionalMacrosUtility(userConnection);
                    await additionalMacrosUtility.FillAdditionalMacrosAsync(report, recordId,
                        reportTemplateSettings.EntitySchemaName, reportTemplateId);
                    docx.Close();
                }
                stream.Seek(0, SeekOrigin.Begin);
                return new PrintFormData(reportTemplateSettings.Caption, stream.ToArray(), "docx");
            }
        }

        private string ChooseBetweenMacrosListAndMacrosSettings(UserConnection userConnection, string macrosList,
            string macrosSettings)
        {
            if (userConnection.GetIsFeatureEnabled("Use7xFiltersForWordReports"))
            {
                return !string.IsNullOrEmpty(macrosSettings) ? macrosSettings : macrosList;
            }
            return macrosList;
        }

        private byte[] GetTemplateFile(UserConnection userConnection, Guid templateId)
        {
            var template = userConnection.EntitySchemaManager
                .GetInstanceByName("SysModuleReport")
                .CreateEntity(userConnection);
            if (!template.FetchFromDB("Id", templateId, new string[] { "File" }))
            {
                throw new Terrasoft.Common.ItemNotFoundException(templateId.ToString());
            }
            return template.GetBytesValue("File");
        }

        private ReportTemplateSettings GetReportTemplateSettings(UserConnection userConnection, Guid templateId)
        {
            var esq = new EntitySchemaQuery(userConnection.EntitySchemaManager, "SysModuleReport");
            var captionColumnName = esq.AddColumn("Caption").Name;
            var macrosListColumnName = esq.AddColumn("MacrosList").Name;
            var macrosSettingsColumnName = esq.AddColumn("MacrosSettings").Name;
            var entitySchemaNameColumnName =
                esq.AddColumn("SysModule.SysModuleEntity.[SysSchema:UId:SysEntitySchemaUId].Name").Name;
            var entity = esq.GetEntity(userConnection, templateId);
            if (entity == null)
            {
                throw new Terrasoft.Common.ItemNotFoundException(templateId.ToString());
            }
            var macrosList = entity.GetTypedColumnValue<string>(macrosListColumnName);
            var macrosSettings = entity.GetTypedColumnValue<string>(macrosSettingsColumnName);
            return new ReportTemplateSettings
            {
                Id = templateId,
                Caption = entity.GetTypedColumnValue<string>(captionColumnName),
                EntitySchemaName = entity.GetTypedColumnValue<string>(entitySchemaNameColumnName),
                MacrosSettings = ChooseBetweenMacrosListAndMacrosSettings(userConnection, macrosList, macrosSettings),
                TemplateData = GetTemplateFile(userConnection, templateId)
            };
        }

        private Dictionary<string, DataValue> GetEntityValuesByColumnName(UserConnection userConnection,
            ReportTemplateSettings reportTemplateSettings, Guid recordId, Collection<string> captions)
        {
            var dicEsq = new Dictionary<string, string>();
            var fillDic = new Dictionary<string, DataValue>();
            if (captions.Count == 0)
            {
                return fillDic;
            }
            using (var scope = ClassFactory.Get<IRootServiceProvider>().CreateScopeWithUserConnection(userConnection))
            {
                var expressionConverterHelper = new EdlExpressionConverterHelper(scope.ServiceProvider);
                var dicMacros = new Dictionary<string, ColumnMacros>();
                var entitySchemaManager = userConnection.EntitySchemaManager;
                var entitySchema = entitySchemaManager.GetInstanceByName(reportTemplateSettings.EntitySchemaName);
                var esq = new EntitySchemaQuery(entitySchemaManager, entitySchema.Name);
                if (string.IsNullOrEmpty(reportTemplateSettings.MacrosSettings))
                {
                    return fillDic;
                }
                var macrosList = Json.Deserialize(reportTemplateSettings.MacrosSettings) as JArray;
                foreach (var item in captions)
                {
                    var fullColumnName = item.Trim();
                    var currentMacrosList = expressionConverterHelper.MacrosList(fullColumnName);
                    var columnName = expressionConverterHelper.GetColumnName(fullColumnName);
                    if (currentMacrosList.Count > 0 && !dicMacros.ContainsKey(fullColumnName))
                    {
                        dicMacros.Add(fullColumnName, new ColumnMacros
                        {
                            Name = fullColumnName,
                            ColumnName = columnName,
                            MacrosList = currentMacrosList
                        });
                    }
                    if (!dicEsq.ContainsKey(columnName))
                    {
                        AddColumnToEntitySchemaQuery(userConnection, esq, columnName, macrosList, dicEsq);
                    }
                }
                var selectingQueryExpressions = esq.Columns.GetSelectingExpressions();
                if (selectingQueryExpressions.Count == 0)
                {
                    return fillDic;
                }
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", recordId));
                var entityCollection = esq.GetEntityCollection(userConnection);
                if (entityCollection.Count > 0)
                {
                    var additionalMacrosUtility = new EdlAdditionalMacrosUtility(userConnection);
                    foreach (var item in dicEsq)
                    {
                        var entity = entityCollection[0];
                        var entityColumnName = entity.Schema.Columns.GetByName(item.Value);
                        var value = additionalMacrosUtility.GetReportColumnValue(entity, entityColumnName);
                        fillDic.Add(item.Key, new DataValue(entityColumnName.DataValueType, value));
                        if (dicMacros.Count(d => d.Value.ColumnName == item.Key) > 0)
                        {
                            foreach (var macrosItem in dicMacros.Where(d => d.Value.ColumnName == item.Key))
                            {
                                var macros = macrosItem.Value;
                                var macrosValue = expressionConverterHelper.GetValue(macros.MacrosList, value);
                                fillDic.Add(macrosItem.Key, new DataValue(macrosValue.ValueType, macrosValue.Data));
                            }
                        }
                    }
                }
                return fillDic;
            }
        }

        private async Task<Dictionary<string, DataValue>> GetEntityValuesByColumnNameAsync(UserConnection userConnection,
            ReportTemplateSettings reportTemplateSettings, Guid recordId, Collection<string> captions)
        {
            var dicEsq = new Dictionary<string, string>();
            var fillDic = new Dictionary<string, DataValue>();
            if (captions.Count == 0)
            {
                return fillDic;
            }
            using (var scope = ClassFactory.Get<IRootServiceProvider>().CreateScopeWithUserConnection(userConnection))
            {
                var expressionConverterHelper = new EdlExpressionConverterHelper(scope.ServiceProvider);
                var dicMacros = new Dictionary<string, ColumnMacros>();
                var entitySchemaManager = userConnection.EntitySchemaManager;
                var entitySchema = entitySchemaManager.GetInstanceByName(reportTemplateSettings.EntitySchemaName);
                var esq = new EntitySchemaQuery(entitySchemaManager, entitySchema.Name);
                if (string.IsNullOrEmpty(reportTemplateSettings.MacrosSettings))
                {
                    return fillDic;
                }
                var macrosList = Json.Deserialize(reportTemplateSettings.MacrosSettings) as JArray;
                foreach (var item in captions)
                {
                    var fullColumnName = item.Trim();
                    var currentMacrosList = expressionConverterHelper.MacrosList(fullColumnName);
                    var columnName = expressionConverterHelper.GetColumnName(fullColumnName);
                    if (currentMacrosList.Count > 0 && !dicMacros.ContainsKey(fullColumnName))
                    {
                        dicMacros.Add(fullColumnName, new ColumnMacros
                        {
                            Name = fullColumnName,
                            ColumnName = columnName,
                            MacrosList = currentMacrosList
                        });
                    }
                    if (!dicEsq.ContainsKey(columnName))
                    {
                        AddColumnToEntitySchemaQuery(userConnection, esq, columnName, macrosList, dicEsq);
                    }
                }
                var selectingQueryExpressions = esq.Columns.GetSelectingExpressions();
                if (selectingQueryExpressions.Count == 0)
                {
                    return fillDic;
                }
                esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Id", recordId));
                var entityCollection = esq.GetEntityCollection(userConnection);
                if (entityCollection.Count > 0)
                {
                    var additionalMacrosUtility = new EdlAdditionalMacrosUtility(userConnection);
                    foreach (var item in dicEsq)
                    {
                        var entity = entityCollection[0];
                        var entityColumnName = entity.Schema.Columns.GetByName(item.Value);
                        var value = additionalMacrosUtility.GetReportColumnValue(entity, entityColumnName);
                        fillDic.Add(item.Key, new DataValue(entityColumnName.DataValueType, value));
                        if (dicMacros.Count(d => d.Value.ColumnName == item.Key) > 0)
                        {
                            foreach (var macrosItem in dicMacros.Where(d => d.Value.ColumnName == item.Key))
                            {
                                var macros = macrosItem.Value;
                                var macrosValue = await expressionConverterHelper.GetValueAsync(macros.MacrosList, value);
                                fillDic.Add(macrosItem.Key, new DataValue(macrosValue.ValueType, macrosValue.Data));
                            }
                        }
                    }
                }
                return fillDic;
            }
        }

        private void AddColumnToEntitySchemaQuery(UserConnection userConnection, EntitySchemaQuery query,
            string caption, JArray columns,
            Dictionary<string, string> dicEsq)
        {
            JObject column = null;
            var macrosColumn = string.Empty;
            for (var i = 0; i < columns.Count; i++)
            {
                var metaPathCaptionColumn = columns[i].Value<string>("metaPathCaption");
                var captionColumn = columns[i].Value<string>("caption");
                metaPathCaptionColumn = metaPathCaptionColumn.Replace("\\", "\\\\");
                captionColumn = captionColumn.Replace("\\", "\\\\");
                if (captionColumn.Trim() == caption.Trim())
                {
                    column = columns[i] as JObject;
                    macrosColumn = captionColumn.Trim();
                    break;
                }
                else if (metaPathCaptionColumn.Trim() == caption.Trim())
                {
                    column = columns[i] as JObject;
                    macrosColumn = metaPathCaptionColumn.Trim();
                    break;
                }
            }
            if (column == null)
            {
                return;
            }
            EntitySchemaQueryColumn queryColumn = null;
            foreach (var esqColumn in query.Columns)
            {
                if (esqColumn.Caption.Value == column.Value<string>("caption")
                    || esqColumn.Caption.Value == column.Value<string>("metaPathCaption"))
                {
                    queryColumn = esqColumn;
                }
            }
            if (queryColumn == null)
            {
                if (string.IsNullOrEmpty(column.Value<string>("aggregationType"))
                    || string.Compare(column.Value<string>("aggregationType"), "None", true) == 0)
                {
                    queryColumn = query.AddColumn(
                        query.RootSchema.GetSchemaColumnPathByMetaPath(column.Value<string>("metaPath")));
                    if (queryColumn.DisplayExpression != null)
                    {
                        var displayValueMetaPath = queryColumn.DisplayExpression.Path;
                        query.RemoveColumn(queryColumn.Name);
                        queryColumn = query.AddColumn(displayValueMetaPath);
                    }
                }
                else
                {
                    EntitySchemaQuery subQuery;
                    var queryColumnName = StringUtilities.CleanUpColumnName(
                        query.RootSchema.GetSchemaColumnPathByMetaPath(column.Value<string>("metaPath")));
                    var uniqueSuffix = query.Columns.Any(x => x.Name == queryColumnName)
                        ? query.Columns.Count.ToString()
                        : string.Empty;
                    queryColumn = query.AddColumn(
                        query.RootSchema.GetSchemaColumnPathByMetaPath(column.Value<string>("metaPath")),
                        (AggregationTypeStrict)Enum.Parse(typeof(AggregationTypeStrict),
                            column.Value<string>("aggregationType")),
                        out subQuery);
                    var subFiltersStr = column.Value<string>("subFilters");
                    if (!string.IsNullOrEmpty(subFiltersStr))
                    {
                        subQuery.AddSerializedFilter(userConnection, subFiltersStr);
                    }
                    queryColumn.Name = queryColumnName + uniqueSuffix;
                }
            }
            queryColumn.UId = !string.IsNullOrEmpty(column.Value<string>("columnUId")) &&
                new Guid(column.Value<string>("columnUId")) != Guid.Empty
                    ? new Guid(column.Value<string>("columnUId"))
                    : Guid.NewGuid();
            if (!string.IsNullOrEmpty(column.Value<string>("caption")))
            {
                queryColumn.Caption = column.Value<string>("caption");
            }
            else if (!string.IsNullOrEmpty(column.Value<string>("metaPathCaption")))
            {
                queryColumn.Caption = column.Value<string>("metaPathCaption");
            }
            queryColumn.IsAlwaysSelect = true;
            queryColumn.IsVisible = true;
            dicEsq.Add(macrosColumn, queryColumn.Name);
        }

        private class ReportTemplateSettings
        {
            public Guid Id { get; set; }

            public string EntitySchemaName { get; set; }

            public string Caption { get; set; }

            public string MacrosSettings { get; set; }

            public byte[] TemplateData { get; set; }
        }
    }
}
