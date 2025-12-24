using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Clients.PdfService;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Expertus.Creatio.Core.Features.PdfService.Models;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.PdfService;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Json;
using Terrasoft.Core;
using Terrasoft.Core.Entities;
using Terrasoft.Nui.ServiceModel.DataContract;
using Terrasoft.Nui.ServiceModel.Extensions;
using EntitySchema = Terrasoft.Core.Entities.EntitySchema;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.PdfService.Handlers;

public class SendOrderDataToPdfServiceHandler : IRequestHandler<SendOrderDataToPdfServiceCommand>
{
    private readonly IDbContext _dbContext;
    private readonly UserConnection _userConnection;
    private readonly EntitySchemaManager _entitySchemaManager;
    private readonly EntitySchema _mainEntitySchema;
    private readonly IPdfServiceClient _pdfServiceClient;

    public SendOrderDataToPdfServiceHandler(
        IDbContext dbContext,
        IUserContext userContext,
        IPdfServiceClient pdfServiceClient)
    {
        _dbContext = dbContext;
        _userConnection = userContext.Connection.AppConnection.SystemUserConnection;
        _entitySchemaManager = userContext.Connection.AppConnection.SystemUserConnection.EntitySchemaManager;
        _mainEntitySchema = _entitySchemaManager.GetInstanceByName("Order");
        _pdfServiceClient = pdfServiceClient;
    }

    public async Task<Unit> Handle(SendOrderDataToPdfServiceCommand request, CancellationToken cancellationToken)
    {
        var columns = await PrepareColumnsInfoAsync(request.ReportId);
        var esq = new EntitySchemaQuery(_userConnection.EntitySchemaManager, "Order");
        esq.SetLocalizationCultureId(DbConst.SysCultures.UA);
        AddEntityColumns(esq, columns);

        var reportTables = await FetchReportTablesAsync(request.ReportId);
        var tableFilterColumns = reportTables.Select(x => new EntityColumnInfo
        {
            ReportTableId = x.Id,
            Path = _mainEntitySchema.FindSchemaColumnPathByMetaPath(x.ObjectColumnPath)
        }).ToList();
        AddEntityColumns(esq, tableFilterColumns);

        var order = esq.GetEntity(_userConnection, request.OrderId);
        var columnValues = GetEntityColumnValues(order, columns);
        var data = new PdfServiceOrderData
        {
            Id = request.OrderId,
            ReportId = request.ReportId,
            Columns = columnValues,
            Tables = reportTables.Select(x => PrepareTableColumnValues(
                x, order, tableFilterColumns.Where(y => y.ReportTableId == x.Id).FirstOrDefault())).ToList()
        };

        await _pdfServiceClient.SendOrderDataAsync(data);

        return Unit.Value;
    }

    private async Task<IEnumerable<EntityColumnInfo>> PrepareColumnsInfoAsync(Guid templateId)
    {
        var macrosSettings = await _dbContext.SysModuleReports
            .AsNoTracking()
            .Where(x => x.Id == templateId)
            .Select(x => x.MacrosSettings)
            .FirstOrDefaultAsync();
        var columns = Json.Deserialize<IEnumerable<EntityColumnInfo>>(macrosSettings);
        return columns.Where(x => !string.IsNullOrEmpty(x.Path));
    }

    private async Task<IEnumerable<SysModuleReportTable>> FetchReportTablesAsync(Guid templateId)
    {
        return await _dbContext.SysModuleReportTables
            .AsNoTracking()
            .Where(x => x.SysModuleReportId == templateId)
            .ToListAsync();
    }

    private PdfServiceOrderTableData PrepareTableColumnValues(
        SysModuleReportTable table,
        Entity entity,
        EntityColumnInfo column)
    {
        var columns = Json.Deserialize<IEnumerable<EntityColumnInfo>>(table.MacrosSettings);
        columns = columns.Where(x => !string.IsNullOrEmpty(x.Path));
        var entitySchema = _entitySchemaManager.GetInstanceByUId((Guid)table.ObjectId!);
        var esq = new EntitySchemaQuery(entitySchema);
        esq.SetLocalizationCultureId(DbConst.SysCultures.UA);
        AddEntityColumns(esq, columns);
        esq.Filters.Add(esq.CreateFilterWithParameters(
            FilterComparisonType.Equal,
            entitySchema.FindSchemaColumnPathByMetaPath(table.ReferenceColumn),
            entity.GetColumnValue(column.ColumnName)));
        if (!string.IsNullOrEmpty(table.FilterSettings))
        {
            var filters = Json.Deserialize<Filters>(table.FilterSettings!);
            esq.Filters.Add((EntitySchemaQueryFilterCollection)QueryExtension
                .BuildEsqFilter(filters, esq, _userConnection));
        }

        var entityCollection = esq.GetEntityCollection(_userConnection);
        var rows = entityCollection.Select(x => GetEntityColumnValues(x, columns));

        return new PdfServiceOrderTableData
        {
            EntityName = entitySchema.Name,
            ReportTableCaption = table.Caption!,
            Rows = rows
        };
    }

    private Dictionary<string, object> GetEntityColumnValues(
        Entity entity,
        IEnumerable<EntityColumnInfo> columns)
    {
        var columnValues = new Dictionary<string, object>();
        foreach (var column in columns)
        {
            var entityColumn = entity.Schema.Columns.GetByName(column.ColumnName);
            var stringValue = entity.GetTypedColumnValue<string>(column.ColumnName);
            if (!string.IsNullOrEmpty(stringValue) && entityColumn.DataValueType is DateDataValueType)
            {
                var date = DateTime.Parse(stringValue);
                stringValue = date.ToString("d");
            }

            if (!columnValues.ContainsKey(column.Path!))
            {
                columnValues.Add(column.Path!, stringValue);
            }
        }

        return columnValues;
    }

    private void AddEntityColumns(
        EntitySchemaQuery esq,
        IEnumerable<EntityColumnInfo> columns)
    {
        foreach (var column in columns)
        {
            var queryColumn = esq.AddColumn(column.Path);
            if (queryColumn.DisplayExpression is not null)
            {
                esq.RemoveColumn(queryColumn.Name);
                queryColumn = esq.AddColumn(queryColumn.DisplayExpression.Path);
            }

            column.ColumnName = queryColumn.Name;
        }
    }
}
