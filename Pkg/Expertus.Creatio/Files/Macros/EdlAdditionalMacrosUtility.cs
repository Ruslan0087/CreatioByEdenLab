using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing.Wordprocessing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Edenlab.Creatio.Abstractions;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Terrasoft.Common;
using Terrasoft.Common.Json;
using Terrasoft.Configuration;
using Terrasoft.Configuration.ReportService;
using Terrasoft.Configuration.SerializedEsqFilterConvertation;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Core.Factories;
using OpenXmlPictures = DocumentFormat.OpenXml.Drawing.Pictures;

namespace Expertus.Creatio.Macros
{
    public class EdlAdditionalMacrosUtility : BaseOpenXmlUtility
    {
        #region Fields: Private

        UserConnection userConnection;
        Dictionary<string, string> columnsName = new Dictionary<string, string>();
        List<string> macrosColumnsCaptions = new List<string>();
        private Dictionary<string, byte[]> _imageBytesCache = new Dictionary<string, byte[]>();

        #endregion

        #region Constructors: Public

        public EdlAdditionalMacrosUtility(UserConnection userConnection)
        {
            this.userConnection = userConnection;
        }

        #endregion

        #region Methods: Private

        private bool CanUse7xFilters()
        {
            return Terrasoft.Configuration.FeatureUtilities.GetIsFeatureEnabled(userConnection, "Use7xFiltersForWordReports");
        }

        private string ChooseBetweenOldAndNewFilterConfiguration(string oldConfig, string newConfig)
        {
            if (CanUse7xFilters())
            {
                return !string.IsNullOrEmpty(newConfig) ? newConfig : oldConfig;
            }
            else
            {
                return oldConfig;
            }
        }

        private JArray GetMacrosSettingsFromEntity(Entity entity)
        {
            var macrosList = entity.GetTypedColumnValue<string>("MacrosList");
            var macrosSettings = entity.GetTypedColumnValue<string>("MacrosSettings");
            return Json.Deserialize(ChooseBetweenOldAndNewFilterConfiguration(macrosList, macrosSettings)) as JArray;
        }

        private string GetFilterSettingsFromEntity(Entity entity)
        {
            var filterData = entity.GetBytesValue("Filter");
            var filterStr = filterData != null ? Encoding.UTF8.GetString(filterData, 0, filterData.Length) : null;
            var filterSettings = entity.GetTypedColumnValue<string>("FilterSettings");
            return ChooseBetweenOldAndNewFilterConfiguration(filterStr, filterSettings);
        }

        private void GetAdditionalMacrosesData(EntityCollection additionalMacroses, string[] macrosCaptionParts,
            string macrosDetailCaption, AdditionalMacrosesData macrosData, string baseSchemaName)
        {
            if (macrosCaptionParts.Length < 2)
            {
                return;
            }
            var baseSchema = userConnection.EntitySchemaManager.FindInstanceByName(baseSchemaName);
            var macrosColumnCaption = string.Empty;
            for (var i = 1; i < macrosCaptionParts.Length; i++)
            {
                macrosColumnCaption += macrosCaptionParts[i];
                if (i != macrosCaptionParts.Length - 1)
                {
                    macrosColumnCaption += ".";
                }
            }
            if (macrosData.Captions.Contains(macrosColumnCaption))
            {
                return;
            }
            foreach (var macros in additionalMacroses)
            {
                var columns = GetMacrosSettingsFromEntity(macros);
                for (var i = 0; i < columns.Count; i++)
                {
                    var column = columns[i];
                    if (macros.GetTypedColumnValue<string>("Caption") == macrosDetailCaption
                        && (column.Value<string>("caption") == macrosColumnCaption ||
                            column.Value<string>("metaPathCaption") == macrosColumnCaption))
                    {
                        macrosData.Captions.Add(macrosColumnCaption);
                        macrosData.SortDirections.Add(column.Value<string>("sort"));
                        macrosData.SortPositions.Add(i + 1);
                        if (macrosData.SchemaUId == Guid.Empty)
                        {
                            macrosData.SchemaUId = macros.GetTypedColumnValue<Guid>("ObjectId");
                            macrosData.AdditionalMacros = macros;
                        }
                        macrosData.ReferenceColumnCaption = macros.GetTypedColumnValue<string>("ReferenceColumn");
                        macrosData.IsEmptyTableHide = macros.GetTypedColumnValue<bool>("IsEmptyTableHide");
                        var objectColumnPath = macros.GetTypedColumnValue<string>("ObjectColumnPath");
                        if (!string.IsNullOrEmpty(objectColumnPath))
                        {
                            macrosData.ObjectColumnPath = objectColumnPath;
                        }
                        else
                        {
                            macrosData.ObjectColumnPath = baseSchema.PrimaryColumn.UId.ToString();
                        }
                    }
                }
            }
        }

        private WordprocessingDocument FillTableFieldsOutsideTables(WordprocessingDocument docx, Guid recordId,
            EntityCollection additionalMacroses, string schemaName, IServiceProvider serviceProvider)
        {
            var openXmlUtility = new EdlOpenXmlUtility(userConnection);
            var dic = openXmlUtility.GetMergeFieldName(docx);
            var dics = new Dictionary<string, DataValue>();
            var expressionConverterHelper = new EdlExpressionConverterHelper(serviceProvider);
            var baseSchema = userConnection.EntitySchemaManager.FindInstanceByName(schemaName);
            foreach (var macrosCaption in dic)
            {
                var currentMacrosList = expressionConverterHelper.MacrosList(macrosCaption);
                var columnName = expressionConverterHelper.GetColumnName(macrosCaption);
                string[] macrosCaptionParts = columnName.Split(new char[] { '.' });
                if (macrosCaptionParts.Length < 2)
                {
                    continue;
                }
                var macrocDetailCaption = macrosCaptionParts[0];
                string macrosColumnCaption = string.Empty;
                for (int z = 1; z < macrosCaptionParts.Length; z++)
                {
                    macrosColumnCaption += macrosCaptionParts[z];
                    if (z != macrosCaptionParts.Length - 1)
                    {
                        macrosColumnCaption += ".";
                    }
                }
                Guid schemaUId = Guid.Empty;
                Entity additionalMacros = null;
                var referenceColumnCaption = string.Empty;
                var baseFilterPath = string.Empty;
                foreach (var macros in additionalMacroses)
                {
                    var columns = GetMacrosSettingsFromEntity(macros);
                    foreach (var column in columns)
                    {
                        var isColumnMatch =
                            macros.GetTypedColumnValue<string>("Caption") == macrocDetailCaption &&
                            (column.Value<string>("caption") == macrosColumnCaption ||
                                column.Value<string>("metaPathCaption") == macrosColumnCaption);
                        if (isColumnMatch)
                        {
                            if (schemaUId == Guid.Empty)
                            {
                                schemaUId = macros.GetTypedColumnValue<Guid>("ObjectId");
                                additionalMacros = macros;
                            }
                            referenceColumnCaption = macros.GetTypedColumnValue<string>("ReferenceColumn");
                            baseFilterPath = macros.GetTypedColumnValue<string>("ObjectColumnPath");
                            if (string.IsNullOrEmpty(baseFilterPath))
                            {
                                baseFilterPath = baseSchema.PrimaryColumn.UId.ToString();
                            }
                        }
                    }
                }
                if (schemaUId == Guid.Empty)
                {
                    continue;
                }
                var entityCollection = GetEntityValuesByColumnName(recordId, schemaUId,
                    new List<string>()
                    {
                        macrosColumnCaption
                    }, new List<string>()
                    {
                        string.Empty
                    },
                    referenceColumnCaption, additionalMacros, schemaName, baseFilterPath, new List<int>
                    {
                        0
                    });
                if (entityCollection == null || entityCollection.Count == 0)
                {
                    dics.Add(macrosCaption, null);
                }
                else
                {
                    var dataValue = GetColumnValue(entityCollection[0], columnsName.First().Value);
                    if (currentMacrosList.Count > 0)
                    {
                        if (!dics.ContainsKey(macrosCaption))
                        {
                            var macrosValue = expressionConverterHelper.GetValue(currentMacrosList, dataValue.Data);
                            dics.Add(macrosCaption, new DataValue(macrosValue.ValueType, macrosValue.Data));
                        }
                    }
                    else
                    {
                        dics.Add(macrosCaption, dataValue);
                    }
                }
            }
            docx = openXmlUtility.GetWordReport(docx, dics);
            return docx;
        }

        private async Task<WordprocessingDocument> FillTableFieldsOutsideTablesAsync(WordprocessingDocument docx, Guid recordId,
            EntityCollection additionalMacroses, string schemaName, IServiceProvider serviceProvider)
        {
            var openXmlUtility = new EdlOpenXmlUtility(userConnection);
            var dic = openXmlUtility.GetMergeFieldName(docx);
            var dics = new Dictionary<string, DataValue>();
            var expressionConverterHelper = new EdlExpressionConverterHelper(serviceProvider);
            var baseSchema = userConnection.EntitySchemaManager.FindInstanceByName(schemaName);
            foreach (var macrosCaption in dic)
            {
                var currentMacrosList = expressionConverterHelper.MacrosList(macrosCaption);
                var columnName = expressionConverterHelper.GetColumnName(macrosCaption);
                string[] macrosCaptionParts = columnName.Split(new char[] { '.' });
                if (macrosCaptionParts.Length < 2)
                {
                    continue;
                }
                var macrocDetailCaption = macrosCaptionParts[0];
                string macrosColumnCaption = string.Empty;
                for (int z = 1; z < macrosCaptionParts.Length; z++)
                {
                    macrosColumnCaption += macrosCaptionParts[z];
                    if (z != macrosCaptionParts.Length - 1)
                    {
                        macrosColumnCaption += ".";
                    }
                }
                Guid schemaUId = Guid.Empty;
                Entity additionalMacros = null;
                var referenceColumnCaption = string.Empty;
                var baseFilterPath = string.Empty;
                foreach (var macros in additionalMacroses)
                {
                    var columns = GetMacrosSettingsFromEntity(macros);
                    foreach (var column in columns)
                    {
                        var isColumnMatch =
                            macros.GetTypedColumnValue<string>("Caption") == macrocDetailCaption &&
                            (column.Value<string>("caption") == macrosColumnCaption ||
                                column.Value<string>("metaPathCaption") == macrosColumnCaption);
                        if (isColumnMatch)
                        {
                            if (schemaUId == Guid.Empty)
                            {
                                schemaUId = macros.GetTypedColumnValue<Guid>("ObjectId");
                                additionalMacros = macros;
                            }
                            referenceColumnCaption = macros.GetTypedColumnValue<string>("ReferenceColumn");
                            baseFilterPath = macros.GetTypedColumnValue<string>("ObjectColumnPath");
                            if (string.IsNullOrEmpty(baseFilterPath))
                            {
                                baseFilterPath = baseSchema.PrimaryColumn.UId.ToString();
                            }
                        }
                    }
                }
                if (schemaUId == Guid.Empty)
                {
                    continue;
                }
                var entityCollection = GetEntityValuesByColumnName(recordId, schemaUId,
                    new List<string>()
                    {
                        macrosColumnCaption
                    }, new List<string>()
                    {
                        string.Empty
                    },
                    referenceColumnCaption, additionalMacros, schemaName, baseFilterPath, new List<int>
                    {
                        0
                    });
                if (entityCollection == null || entityCollection.Count == 0)
                {
                    dics.Add(macrosCaption, null);
                }
                else
                {
                    var dataValue = GetColumnValue(entityCollection[0], columnsName.First().Value);
                    if (currentMacrosList.Count > 0)
                    {
                        if (!dics.ContainsKey(macrosCaption))
                        {
                            var macrosValue = await expressionConverterHelper.GetValueAsync(currentMacrosList, dataValue.Data);
                            dics.Add(macrosCaption, new DataValue(macrosValue.ValueType, macrosValue.Data));
                        }
                    }
                    else
                    {
                        dics.Add(macrosCaption, dataValue);
                    }
                }
            }
            docx = openXmlUtility.GetWordReport(docx, dics);
            return docx;
        }

        private EntityCollection GetEntityValuesByColumnName(Guid entityId, Guid objectId, List<string> captions,
            List<string> sortDirections, string referenceColumnName, Entity additionalMacros, string baseSchemaName,
            string baseFilterPath, List<int> sortPositions)
        {
            var entitySchemaManager = userConnection.EntitySchemaManager;
            var baseEntitySchema = entitySchemaManager.GetInstanceByName(baseSchemaName);
            object filterValue = entityId;
            if (baseFilterPath.ToLower() != baseEntitySchema.PrimaryColumn.UId.ToString().ToLower())
            {
                var filterValueEsq = new EntitySchemaQuery(entitySchemaManager, baseEntitySchema.Name);
                var filterValueColumn = filterValueEsq.AddColumn(
                    baseEntitySchema.GetSchemaColumnPathByMetaPath(baseFilterPath));
                var filterEntity = filterValueEsq.GetEntity(userConnection, entityId);
                if (filterEntity != null)
                {
                    var schemaColumn = filterEntity.Schema.Columns.GetByName(filterValueColumn.Name);
                    filterValue = filterEntity.GetTypedColumnValue<object>(schemaColumn.ColumnValueName);
                }
            }
            var entitySchema = entitySchemaManager.GetInstanceByUId(objectId);
            var esq = new EntitySchemaQuery(entitySchemaManager, entitySchema.Name);
            var macrosList = GetMacrosSettingsFromEntity(additionalMacros);
            columnsName = new Dictionary<string, string>();
            for (var index = 0; index < captions.Count; index++)
            {
                AddColumnToEntitySchemaQuery(esq, captions[index], sortDirections[index], sortPositions[index],
                    macrosList);
            }
            string referenceColumnPath;
            if (IsMetaPath(referenceColumnName))
            {
                referenceColumnPath = entitySchema.GetSchemaColumnPathByMetaPath(referenceColumnName);
            }
            else
            {
                referenceColumnPath = FindByCaption(entitySchema, referenceColumnName).Name;
            }
            esq.Filters.Add(
                esq.CreateFilterWithParameters(FilterComparisonType.Equal, referenceColumnPath, filterValue));
            var filterStr = GetFilterSettingsFromEntity(additionalMacros);
            if (!string.IsNullOrEmpty(filterStr))
            {
                esq.AddSerializedFilter(userConnection, filterStr);
            }
            return esq.GetEntityCollection(userConnection);
        }

        private void AddColumnToEntitySchemaQuery(EntitySchemaQuery query, string caption, string sortDirection,
            int orderPosition, JArray columns)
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
                if (string.IsNullOrEmpty(column.Value<string>("aggregationType")) ||
                    string.Compare(column.Value<string>("aggregationType"), "None", true) == 0)
                {
                    queryColumn = query.AddColumn(
                        query.RootSchema.GetSchemaColumnPathByMetaPath(column.Value<string>("metaPath")));
                    if (queryColumn.DisplayExpression != null)
                    {
                        string displayValueMetaPath = queryColumn.DisplayExpression.Path;
                        query.RemoveColumn(queryColumn.Name);
                        queryColumn = query.AddColumn(displayValueMetaPath);
                    }
                }
                else
                {
                    EntitySchemaQuery subQuery = null;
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
                    queryColumn.Name = StringUtilities.CleanUpColumnName(
                        query.RootSchema.GetSchemaColumnPathByMetaPath(column.Value<string>("metaPath")));
                }
            }
            if (!string.IsNullOrEmpty(sortDirection))
            {
                queryColumn.OrderDirection = (OrderDirection)Enum.Parse(typeof(OrderDirection), sortDirection);
                queryColumn.OrderPosition = orderPosition;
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
            if (!columnsName.ContainsKey(macrosColumn))
            {
                columnsName.Add(macrosColumn, queryColumn.Name);
            }
        }

        private T GetFirstParent<T>(OpenXmlElement element)
            where T : OpenXmlElement
        {
            if (element.Parent == null)
            {
                return null;
            }
            if (element.Parent.GetType() == typeof(T))
            {
                return element.Parent as T;
            }
            return GetFirstParent<T>(element.Parent);
        }

        private EntityCollection GetAllAdditionalMacros(Guid templateId)
        {
            var entitySchemaManager = userConnection.EntitySchemaManager;
            var additionalMacrosES = entitySchemaManager.GetInstanceByName("SysModuleReportTable");
            var additionalMacrosESQ = new EntitySchemaQuery(entitySchemaManager, additionalMacrosES.Name);
            additionalMacrosESQ.AddColumn("MacrosList");
            additionalMacrosESQ.AddColumn("MacrosSettings");
            additionalMacrosESQ.AddColumn("ObjectId");
            additionalMacrosESQ.AddColumn("ReferenceColumn");
            additionalMacrosESQ.AddColumn("Caption");
            additionalMacrosESQ.AddColumn("Filter");
            additionalMacrosESQ.AddColumn("FilterSettings");
            additionalMacrosESQ.AddColumn("ObjectColumnPath");
            additionalMacrosESQ.AddColumn("ObjectColumnCaption");
            additionalMacrosESQ.AddColumn("ReferenceColumnCaption");
            additionalMacrosESQ.AddColumn("IsEmptyTableHide");
            additionalMacrosESQ.Filters.Add(
                additionalMacrosESQ.CreateFilterWithParameters(
                    FilterComparisonType.Equal,
                    "SysModuleReport", templateId));
            return additionalMacrosESQ.GetEntityCollection(userConnection);
        }

        /// <summary>
        /// Returns report date column value.
        /// </summary>
        /// <param name="value">Column value.</param>
        /// <returns>String.</returns>
        private string GetReportDateColumnValue(string value)
        {
            DateTime date = DateTime.Parse(value);
            return date.ToString("d");
        }

        /// <summary>
        /// Returns report decimal column value.
        /// </summary>
        /// <param name="decimalValue">Decimal value.</param>
        /// <param name="separator">Number decimal separator.</param>
        /// <returns>String.</returns>
        private string GetReportDecimalColumnValue(Entity entity, EntitySchemaColumn entityColumn)
        {
            decimal decimalValue = entity.GetTypedColumnValue<decimal>(entityColumn);
            return FormatDecimalValue(decimalValue);
        }

        private string FormatDecimalValue(decimal value)
        {
            string formattedValue = string.Empty;
            string separator = Terrasoft.Core.Configuration.SysSettings.GetValue<string>(userConnection, "ReportDecimalSeparator", string.Empty);
            if (!string.IsNullOrEmpty(separator))
            {
                NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
                {
                    NumberDecimalSeparator = separator,
                    NumberGroupSeparator = string.Empty
                };
                formattedValue = value.ToString(numberFormatInfo);
            }
            else
            {
                formattedValue = value.ToString();
            }
            return formattedValue;
        }

        private DataValue GetColumnValue(Entity entity, string columnName)
        {
            var column = entity.Schema.Columns.GetByName(columnName);
            object value = GetReportColumnValue(entity, column);
            return new DataValue(column.DataValueType, value);
        }

        private EntitySchemaColumn FindByCaption(EntitySchema schema, string caption)
        {
            foreach (var item in schema.Columns)
            {
                if (item.Caption.Value.Equals(caption))
                {
                    return item;
                }
            }
            return null;
        }

        private void ClonePicture(MainDocumentPart mainDocumentPart, OpenXmlPictures.Picture picture)
        {
            string imageId = picture.BlipFill.Blip.Embed.Value;
            int picturesCount = mainDocumentPart.GetPartsOfType<ImagePart>().Count();
            ImagePart mediaPart = (ImagePart)mainDocumentPart.GetPartById(imageId);
            ImagePart newMediaPart = mainDocumentPart.AddImagePart(mediaPart.ContentType);
            byte[] imageBytes = GetImageBytesFromMainDocumentPart(mainDocumentPart, imageId);
            using (var mediaStream = new MemoryStream(imageBytes))
            {
                newMediaPart.FeedData(mediaStream);
            }
            string newMediaPartId = mainDocumentPart.GetIdOfPart(newMediaPart);
            string newImageId = (picturesCount + 1).ToString();
            DocProperties docProperties = WordFieldUtility.GetPictureDocProperties(picture);
            docProperties.Id.InnerText = newImageId;
            picture.BlipFill.Blip.Embed.Value = newMediaPartId;
            picture.NonVisualPictureProperties.NonVisualDrawingProperties.Id.InnerText = newImageId;
        }

        private void RemovePicture(MainDocumentPart mainDocumentPart, OpenXmlPictures.Picture picture)
        {
            string mediaId = picture.BlipFill.Blip.Embed.Value;
            try
            {
                mainDocumentPart.DeletePart(mediaId);
            }
            catch (ArgumentOutOfRangeException)
            {
                //Do nothing
            }
            if (picture.Parent != null)
            {
                picture.Parent.RemoveChild<OpenXmlPictures.Picture>(picture);
            }
        }

        private bool IsMetaPath(string path)
        {
            string firstRefElement = path.Split('.')[0];
            Guid newGuid;
            return Guid.TryParse(firstRefElement, out newGuid);
        }

        private string GetReportMoneyColumnValue(Entity entity, EntitySchemaColumn entityColumn)
        {
            decimal value = Math.Round(entity.GetTypedColumnValue<decimal>(entityColumn),
                Terrasoft.Core.Configuration.SysSettings.GetValue(entity.UserConnection,
                    "MoneyFieldDisplayPrecision", 2), MidpointRounding.AwayFromZero);
            return FormatDecimalValue(value);
        }

        private void FillMacrosColumnCaptions(EntityCollection additionalMacroses)
        {
            foreach (Entity macros in additionalMacroses)
            {
                var columns = GetMacrosSettingsFromEntity(macros);
                foreach (var column in columns)
                {
                    macrosColumnsCaptions.Add(string.Format("{0}.{1}", macros.GetTypedColumnValue<string>("Caption"),
                        column.Value<string>("caption")));
                }
            }
        }

        private void FillMacrosData(string macrosCaption, string schemaName, EntityCollection additionalMacroses,
            Dictionary<string, AdditionalMacrosesData> additionalMacrosesData)
        {
            string[] macrosCaptionParts = Regex.Split(macrosCaption, @"\.(?=\S+)");
            string macrosDetailCaption = macrosCaptionParts[0];
            if (!additionalMacrosesData.ContainsKey(macrosDetailCaption))
            {
                additionalMacrosesData.Add(macrosDetailCaption, new AdditionalMacrosesData());
            }
            GetAdditionalMacrosesData(additionalMacroses, macrosCaptionParts, macrosDetailCaption,
                additionalMacrosesData[macrosDetailCaption], schemaName);
        }

        private void FillConversionMacrosData(string fullColumnName, string macrosCaption,
            Dictionary<string, ColumnMacros> dicMacros, IServiceProvider serviceProvider)
        {
            var expressionConverterHelper = new EdlExpressionConverterHelper(serviceProvider);
            List<ExpressionConverterElement> currentMacrosList = expressionConverterHelper.MacrosList(fullColumnName);
            if (currentMacrosList.Count > 0 && !dicMacros.ContainsKey(fullColumnName))
            {
                dicMacros.Add(fullColumnName, new ColumnMacros
                {
                    Name = fullColumnName,
                    ColumnName = macrosCaption,
                    MacrosList = currentMacrosList
                });
            }
        }

        private void FillMacrosDataFromSimpleFields(TableRow tableRow, string schemaName,
            EntityCollection additionalMacroses,
            Dictionary<string, AdditionalMacrosesData> additionalMacrosesData,
            Dictionary<string, ColumnMacros> dicMacros,
            IServiceProvider serviceProvider)
        {
            var expressionConverterHelper = new EdlExpressionConverterHelper(serviceProvider);
            foreach (var simpleField in tableRow.Descendants<SimpleField>())
            {
                string fullColumnName = WordFieldUtility.GetFieldName(simpleField);
                string macrosCaption = expressionConverterHelper.GetColumnName(fullColumnName);
                FillConversionMacrosData(fullColumnName, macrosCaption, dicMacros, serviceProvider);
                FillMacrosData(macrosCaption, schemaName, additionalMacroses, additionalMacrosesData);
            }
        }

        private void FillMacrosDataFromPictureFields(TableRow tableRow, string schemaName,
            EntityCollection additionalMacroses,
            Dictionary<string, AdditionalMacrosesData> additionalMacrosesData)
        {
            foreach (var pictureField in tableRow.Descendants<OpenXmlPictures.Picture>())
            {
                DocProperties pictureProperties = WordFieldUtility.GetPictureDocProperties(pictureField);
                string macrosCaption = tableRow.Descendants<DocProperties>()
                    .FirstOrDefault(x => x.Id.InnerText == pictureProperties.Id.InnerText).Name.Value;
                FillMacrosData(macrosCaption, schemaName, additionalMacroses, additionalMacrosesData);
            }
        }

        private void FillMacrosData(Table table, string schemaName, EntityCollection additionalMacroses,
            out Dictionary<string, AdditionalMacrosesData> additionalMacrosesData,
            out Dictionary<string, ColumnMacros> dicMacros,
            IServiceProvider serviceProvider)
        {
            dicMacros = new Dictionary<string, ColumnMacros>();
            additionalMacrosesData = new Dictionary<string, AdditionalMacrosesData>();
            foreach (TableRow tableRow in table.ChildElements.OfType<TableRow>())
            {
                FillMacrosDataFromSimpleFields(tableRow, schemaName, additionalMacroses, additionalMacrosesData,
                    dicMacros, serviceProvider);
                FillMacrosDataFromPictureFields(tableRow, schemaName, additionalMacroses, additionalMacrosesData);
            }
        }

        private bool IsPictureUsedInDocument(WordprocessingDocument docx, string pictureId)
        {
            return new OpenXmlElement[] { docx.MainDocumentPart.Document }
                .Concat(docx.MainDocumentPart.HeaderParts.Select(headerPart => headerPart.Header))
                .Concat(docx.MainDocumentPart.FooterParts.Select(footerPart => footerPart.Footer))
                .SelectMany(elementContainer => elementContainer.Descendants<OpenXmlPictures.Picture>())
                .Any(x => x.BlipFill.Blip.Embed.Value == pictureId);
        }

        private void CollectUnusedPictures(WordprocessingDocument docx, Table table,
            List<OpenXmlPictures.Picture> unusedPictures)
        {
            foreach (TableRow tableRow in table.ChildElements.OfType<TableRow>())
            {
                foreach (OpenXmlPictures.Picture picture in tableRow.Descendants<OpenXmlPictures.Picture>())
                {
                    string pictureId = picture.BlipFill.Blip.Embed.Value;
                    if (!IsPictureUsedInDocument(docx, pictureId))
                    {
                        unusedPictures.Add(picture);
                    }
                }
            }
        }

        private void RemoveUnusedResources(WordprocessingDocument docx, List<OpenXmlPictures.Picture> unusedPictures,
            List<Table> tablesToDelete)
        {
            foreach (var picture in unusedPictures)
            {
                RemovePicture(docx.MainDocumentPart, picture);
            }
            unusedPictures.Clear();
            foreach (var table in tablesToDelete)
            {
                table.Parent.RemoveChild(table);
            }
            tablesToDelete.Clear();
        }

        private void FillTableUsingMacrosData(Guid recordId, string schemaName, WordprocessingDocument docx,
            Table table, Dictionary<string, AdditionalMacrosesData> additionalMacrosesData,
            Dictionary<string, ColumnMacros> dicMacros, List<Table> tablesToDelete,
            IServiceProvider serviceProvider)
        {
            var expressionConverterHelper = new EdlExpressionConverterHelper(serviceProvider);
            TableRow macrosRow = null;
            var rows = table.ChildElements.OfType<TableRow>().ToArray();
            var config = new ReportConfig(userConnection);
            foreach (var macrosDataItem in additionalMacrosesData)
            {
                var macrosData = macrosDataItem.Value;
                var macrosDetailCaption = macrosDataItem.Key;
                if (macrosData.SchemaUId == Guid.Empty)
                {
                    continue;
                }
                var entityCollection = GetEntityValuesByColumnName(recordId,
                    macrosData.SchemaUId, macrosData.Captions, macrosData.SortDirections,
                    macrosData.ReferenceColumnCaption, macrosData.AdditionalMacros, schemaName,
                    macrosDataItem.Value.ObjectColumnPath, macrosData.SortPositions);
                if (entityCollection.Count == 0 && macrosData.IsEmptyTableHide)
                {
                    tablesToDelete.Add(table);
                }
                for (var i = 0; i < entityCollection.Count; i++)
                {
                    for (var j = 0; j < rows.Length; j++)
                    {
                        macrosRow = rows[j];
                        var tableRow = macrosRow.Clone() as TableRow;
                        var values = new Dictionary<string, DataValue>();
                        foreach (var columnName in columnsName)
                        {
                            var cleanColumnName = string.Concat(macrosDetailCaption, ".", columnName.Key);
                            var columnValue = GetColumnValue(entityCollection[i], columnName.Value);
                            values.Add(cleanColumnName, columnValue);
                            if (dicMacros.Count(d => d.Value.ColumnName == cleanColumnName) > 0)
                            {
                                foreach (var macrosItem in dicMacros.Where(d => d.Value.ColumnName == cleanColumnName))
                                {
                                    var macros = macrosItem.Value;
                                    var macrosValue =
                                        expressionConverterHelper.GetValue(macros.MacrosList, columnValue.Data);
                                    values.Add(macrosItem.Key, new DataValue(macrosValue.ValueType, macrosValue.Data));
                                }
                            }
                        }
                        foreach (var picture in tableRow.Descendants<OpenXmlPictures.Picture>())
                        {
                            ClonePicture(docx.MainDocumentPart, picture);
                        }
                        if (!tableRow.Descendants<SimpleField>().Any() &&
                            !tableRow.Descendants<OpenXmlPictures.Picture>().Any())
                        {
                            continue;
                        }
                        if (macrosRow.Parent != table)
                        {
                            continue;
                        }
                        WordFieldUtility.FillWordFieldsInElement(values, tableRow, docx.MainDocumentPart, config);
                        table.InsertBefore(tableRow, macrosRow);
                        if (i == entityCollection.Count - 1)
                        {
                            table.RemoveChild(macrosRow);
                        }
                    }
                }
            }
        }

        private async Task FillTableUsingMacrosDataAsync(Guid recordId, string schemaName, WordprocessingDocument docx,
            Table table, Dictionary<string, AdditionalMacrosesData> additionalMacrosesData,
            Dictionary<string, ColumnMacros> dicMacros, List<Table> tablesToDelete,
            IServiceProvider serviceProvider)
        {
            var expressionConverterHelper = new EdlExpressionConverterHelper(serviceProvider);
            TableRow macrosRow = null;
            var rows = table.ChildElements.OfType<TableRow>().ToArray();
            var config = new ReportConfig(userConnection);
            foreach (var macrosDataItem in additionalMacrosesData)
            {
                var macrosData = macrosDataItem.Value;
                var macrosDetailCaption = macrosDataItem.Key;
                if (macrosData.SchemaUId == Guid.Empty)
                {
                    continue;
                }
                var entityCollection = GetEntityValuesByColumnName(recordId,
                    macrosData.SchemaUId, macrosData.Captions, macrosData.SortDirections,
                    macrosData.ReferenceColumnCaption, macrosData.AdditionalMacros, schemaName,
                    macrosDataItem.Value.ObjectColumnPath, macrosData.SortPositions);
                if (entityCollection.Count == 0 && macrosData.IsEmptyTableHide)
                {
                    tablesToDelete.Add(table);
                }
                for (var i = 0; i < entityCollection.Count; i++)
                {
                    for (var j = 0; j < rows.Length; j++)
                    {
                        macrosRow = rows[j];
                        var tableRow = macrosRow.Clone() as TableRow;
                        var values = new Dictionary<string, DataValue>();
                        foreach (var columnName in columnsName)
                        {
                            var cleanColumnName = string.Concat(macrosDetailCaption, ".", columnName.Key);
                            var columnValue = GetColumnValue(entityCollection[i], columnName.Value);
                            values.Add(cleanColumnName, columnValue);
                            if (dicMacros.Count(d => d.Value.ColumnName == cleanColumnName) > 0)
                            {
                                foreach (var macrosItem in dicMacros.Where(d => d.Value.ColumnName == cleanColumnName))
                                {
                                    var macros = macrosItem.Value;
                                    var macrosValue =
                                        await expressionConverterHelper.GetValueAsync(macros.MacrosList, columnValue.Data);
                                    values.Add(macrosItem.Key, new DataValue(macrosValue.ValueType, macrosValue.Data));
                                }
                            }
                        }
                        foreach (var picture in tableRow.Descendants<OpenXmlPictures.Picture>())
                        {
                            ClonePicture(docx.MainDocumentPart, picture);
                        }
                        if (!tableRow.Descendants<SimpleField>().Any() &&
                            !tableRow.Descendants<OpenXmlPictures.Picture>().Any())
                        {
                            continue;
                        }
                        if (macrosRow.Parent != table)
                        {
                            continue;
                        }
                        WordFieldUtility.FillWordFieldsInElement(values, tableRow, docx.MainDocumentPart, config);
                        table.InsertBefore(tableRow, macrosRow);
                        if (i == entityCollection.Count - 1)
                        {
                            table.RemoveChild(macrosRow);
                        }
                    }
                }
            }
        }

        private void FillTableAdditionalMacros(WordprocessingDocument docx, Table table, string schemaName,
            EntityCollection additionalMacroses, Guid recordId, List<Table> tablesToDelete,
            List<OpenXmlPictures.Picture> unusedPictures,
            IServiceProvider serviceProvider)
        {
            FillMacrosData(table, schemaName, additionalMacroses, out var additionalMacrosesData, out var dicMacros, serviceProvider);
            FillTableUsingMacrosData(recordId, schemaName, docx, table, additionalMacrosesData, dicMacros,
                tablesToDelete, serviceProvider);
            CollectUnusedPictures(docx, table, unusedPictures);
        }

        private async Task FillTableAdditionalMacrosAsync(WordprocessingDocument docx, Table table, string schemaName,
            EntityCollection additionalMacroses, Guid recordId, List<Table> tablesToDelete,
            List<OpenXmlPictures.Picture> unusedPictures,
            IServiceProvider serviceProvider)
        {
            FillMacrosData(table, schemaName, additionalMacroses, out var additionalMacrosesData, out var dicMacros, serviceProvider);
            await FillTableUsingMacrosDataAsync(recordId, schemaName, docx, table, additionalMacrosesData, dicMacros,
                tablesToDelete, serviceProvider);
            CollectUnusedPictures(docx, table, unusedPictures);
        }

        private byte[] GetImageBytesFromMainDocumentPart(MainDocumentPart mainDocumentPart, string imageId)
        {
            // Cache result because, can’t open a file in the zip package more than once for writing.
            if (_imageBytesCache.TryGetValue(imageId, out var imageBytes))
            {
                return imageBytes;
            }
            else
            {
                var imagePart = (ImagePart)mainDocumentPart.GetPartById(imageId);
                using (var imageStream = imagePart.GetStream())
                {
                    imageBytes = imageStream.ReadAllBytes();
                    _imageBytesCache.Add(imageId, imageBytes);
                }
                return imageBytes;
            }
        }

        #endregion

        #region Methods: Internal

        internal WordprocessingDocument FillAdditionalMacros(WordprocessingDocument docx, Guid recordId,
            string schemaName, Guid templateId)
        {
            using (var scope = ClassFactory.Get<IRootServiceProvider>().CreateScopeWithUserConnection(userConnection))
            {
                var additionalMacroses = GetAllAdditionalMacros(templateId);
                if (additionalMacroses.Count == 0)
                {
                    return docx;
                }
                FillMacrosColumnCaptions(additionalMacroses);
                ConvertFieldCodes(docx.MainDocumentPart.Document, false, new Dictionary<string, DataValue>());
                var unusedPictures = new List<OpenXmlPictures.Picture>();
                var tablesToDelete = new List<Table>();
                foreach (var table in docx.MainDocumentPart.Document.Descendants<Table>())
                {
                    if (table.Descendants<SimpleField>().Any() || table.Descendants<OpenXmlPictures.Picture>().Any())
                    {
                        FillTableAdditionalMacros(docx, table, schemaName, additionalMacroses, recordId, tablesToDelete,
                            unusedPictures, scope.ServiceProvider);
                    }
                }
                foreach (var hpart in docx.MainDocumentPart.HeaderParts)
                {
                    foreach (var table in hpart.Header.Descendants<Table>())
                    {
                        FillTableAdditionalMacros(docx, table, schemaName, additionalMacroses, recordId, tablesToDelete,
                            unusedPictures, scope.ServiceProvider);
                    }
                    hpart.Header.Save();
                }
                foreach (var fpart in docx.MainDocumentPart.FooterParts)
                {
                    foreach (var table in fpart.Footer.Descendants<Table>())
                    {
                        FillTableAdditionalMacros(docx, table, schemaName, additionalMacroses, recordId, tablesToDelete,
                            unusedPictures, scope.ServiceProvider);
                    }
                    fpart.Footer.Save();
                }
                RemoveUnusedResources(docx, unusedPictures, tablesToDelete);
                FillTableFieldsOutsideTables(docx, recordId, additionalMacroses, schemaName, scope.ServiceProvider);
                docx.MainDocumentPart.Document.Save();
                return docx;
            }
        }

        internal async Task<WordprocessingDocument> FillAdditionalMacrosAsync(WordprocessingDocument docx, Guid recordId,
            string schemaName, Guid templateId)
        {
            using (var scope = ClassFactory.Get<IRootServiceProvider>().CreateScopeWithUserConnection(userConnection))
            {
                var additionalMacroses = GetAllAdditionalMacros(templateId);
                if (additionalMacroses.Count == 0)
                {
                    return docx;
                }
                FillMacrosColumnCaptions(additionalMacroses);
                ConvertFieldCodes(docx.MainDocumentPart.Document, false, new Dictionary<string, DataValue>());
                var unusedPictures = new List<OpenXmlPictures.Picture>();
                var tablesToDelete = new List<Table>();
                foreach (var table in docx.MainDocumentPart.Document.Descendants<Table>())
                {
                    if (table.Descendants<SimpleField>().Any() || table.Descendants<OpenXmlPictures.Picture>().Any())
                    {
                        await FillTableAdditionalMacrosAsync(docx, table, schemaName, additionalMacroses, recordId, tablesToDelete,
                            unusedPictures, scope.ServiceProvider);
                    }
                }
                foreach (var hpart in docx.MainDocumentPart.HeaderParts)
                {
                    foreach (var table in hpart.Header.Descendants<Table>())
                    {
                        await FillTableAdditionalMacrosAsync(docx, table, schemaName, additionalMacroses, recordId, tablesToDelete,
                            unusedPictures, scope.ServiceProvider);
                    }
                    hpart.Header.Save();
                }
                foreach (var fpart in docx.MainDocumentPart.FooterParts)
                {
                    foreach (var table in fpart.Footer.Descendants<Table>())
                    {
                        await FillTableAdditionalMacrosAsync(docx, table, schemaName, additionalMacroses, recordId, tablesToDelete,
                            unusedPictures, scope.ServiceProvider);
                    }
                    fpart.Footer.Save();
                }
                RemoveUnusedResources(docx, unusedPictures, tablesToDelete);
                await FillTableFieldsOutsideTablesAsync(docx, recordId, additionalMacroses, schemaName, scope.ServiceProvider);
                docx.MainDocumentPart.Document.Save();
                return docx;
            }
        }

        #endregion

        #region Methods: Public

        /// <summary>
        /// Returns report column value.
        /// </summary>
        /// <param name="entity">Entity.</param>
        /// <param name="entityColumn">Entity schema column.</param>
        /// <returns>Object.</returns>
        public object GetReportColumnValue(Entity entity, EntitySchemaColumn entityColumn)
        {
            using (var scope = ClassFactory.Get<IRootServiceProvider>().CreateScopeWithUserConnection(userConnection))
            {
                if (entityColumn.DataValueType is BinaryDataValueType ||
                    entityColumn.DataValueType is ImageDataValueType)
                {
                    return entity.GetStreamValue(entityColumn.Name);
                }
                else
                {
                    var stringValue = entity.GetTypedColumnValue<string>(entityColumn);
                    if (!string.IsNullOrEmpty(stringValue))
                    {
                        if (entityColumn.DataValueType is DateDataValueType)
                        {
                            stringValue = GetReportDateColumnValue(stringValue);
                        }
                        if (entityColumn.DataValueType is FloatDataValueType)
                        {
                            if (entityColumn.DataValueType is MoneyDataValueType)
                            {
                                stringValue = GetReportMoneyColumnValue(entity, entityColumn);
                            }
                            else
                            {
                                stringValue = GetReportDecimalColumnValue(entity, entityColumn);
                            }
                        }
                    }
                    return stringValue;
                }
            }
        }

        #endregion

        #region Class: AdditionalMacrosesData

        class AdditionalMacrosesData
        {
            #region Constructors: Public

            public AdditionalMacrosesData()
            {
                Captions = new List<string>();
                SortDirections = new List<string>();
            }

            #endregion

            #region Properties: Public

            public List<string> Captions { get; set; }

            public List<string> SortDirections { get; set; }

            public List<int> SortPositions { get; } = new List<int>();

            public Guid SchemaUId { get; set; }

            public string ReferenceColumnCaption { get; set; }

            public Entity AdditionalMacros { get; set; }

            public string ObjectColumnPath { get; set; }

            public string ObjectColumnCaption { get; set; }

            public bool IsEmptyTableHide { get; set; }

            #endregion
        }

        #endregion
    }
}
