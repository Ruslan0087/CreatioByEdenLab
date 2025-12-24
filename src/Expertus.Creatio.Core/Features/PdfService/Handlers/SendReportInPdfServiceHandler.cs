using Edenlab.Creatio.Abstractions.SchemaManagers;
using Expertus.Creatio.Abstractions.Clients.PdfService;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Expertus.Creatio.Core.Features.PdfService.Models;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.PdfService;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Json;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.PdfService.Handlers;

public class SendReportInPdfServiceHandler : IRequestHandler<SendReportInPdfServiceCommand>
{
    private readonly IDbContext _dbContext;
    private readonly IPdfServiceClient _pdfServiceClient;
    private readonly IEntitySchemaManager _entitySchemaManager;
    private readonly ILogger<SendReportInPdfServiceHandler> _logger;

    public SendReportInPdfServiceHandler(
        IDbContext dbContext,
        IPdfServiceClient pdfServiceClient,
        IEntitySchemaManager entitySchemaManager,
        ILogger<SendReportInPdfServiceHandler> logger)
    {
        _dbContext = dbContext;
        _pdfServiceClient = pdfServiceClient;
        _entitySchemaManager = entitySchemaManager;
        _logger = logger;
    }

    public async Task<Unit> Handle(SendReportInPdfServiceCommand request, CancellationToken cancellationToken)
    {
        var sysModuleReport = await FetchSysModuleReportAsync(request.Id, cancellationToken);
        _logger.LogInformation("Sending report {@Caption} to Pdf service started", sysModuleReport.Caption);
        var report = new PdfServiceReport
        {
            Id = sysModuleReport.Id,
            Caption = sysModuleReport.Caption,
            Entity = "Order",
            Columns = FetchReportColumns(sysModuleReport.MacrosSettings!),
            File = sysModuleReport.File,
            Tables = await FetchReportTablesAsync(request.Id, cancellationToken)
        };
        await _pdfServiceClient.SendReportAsync(report);
        return Unit.Value;
    }

    private IEnumerable<PdfServiceReportEntityColumn> FetchReportColumns(string macrosSettings)
    {
        var settings = Json.Deserialize<IEnumerable<MacrosSettings>>(macrosSettings!);

        foreach (var setting in settings)
        {
            yield return new PdfServiceReportEntityColumn
            {
                Name = setting.Caption,
                Path = setting.Path
            };
        }
    }

    private async Task<IEnumerable<PdfServiceReportTable>> FetchReportTablesAsync(Guid reportId, CancellationToken cancellationToken)
    {
        var tables = await _dbContext.SysModuleReportTables
            .Where(x => x.SysModuleReportId == reportId)
            .Select(x => new
            {
                x.MacrosSettings,
                x.ObjectId,
                x.Caption
            }).ToListAsync(cancellationToken);

        var reportTables = new List<PdfServiceReportTable>();

        foreach (var table in tables)
        {
            reportTables.Add(new PdfServiceReportTable
            {
                Columns = FetchReportColumns(table.MacrosSettings!).ToList(),
                Entity = _entitySchemaManager.GetSchemaById(table.ObjectId!.Value).Name,
                Caption = table.Caption
            });
        }

        return reportTables;
    }

    private async Task<SysModuleReport> FetchSysModuleReportAsync(Guid reportId, CancellationToken cancellationToken)
    {
        var report = await _dbContext.SysModuleReports
            .Where(x => x.Id == reportId)
            .Select(x => new SysModuleReport
            {
                Id = x.Id,
                MacrosSettings = x.MacrosSettings,
                File = x.File,
                Caption = x.Caption
            })
            .FirstOrDefaultAsync(cancellationToken);

        return report!;
    }
}
