using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class SysModuleReportTablesInterceptor : BaseEntityInterceptor<SysModuleReportTable>
{
    private readonly IDbContext _dbContext;
    private readonly IMediator _mediator;
    private readonly IDateTimeService _dateTimeService;

    public SysModuleReportTablesInterceptor(
        IDbContext dbContext,
        IMediator mediator,
        IDateTimeService dateTimeService)
    {
        _dbContext = dbContext;
        _mediator = mediator;
        _dateTimeService = dateTimeService;
    }

    public override async ValueTask BeforeSaveAsync(SysModuleReportTable entity)
    {
        await SetMacrosSettingsWithPathAsync(entity);
    }

    public override async ValueTask AfterDeleteAsync(SysModuleReportTable entity)
    {
        await UpdateReportAsync(entity.SysModuleReportId);
    }

    public override async ValueTask AfterSaveAsync(SysModuleReportTable entity)
    {
        await UpdateReportAsync(entity.SysModuleReportId);
    }

    private async Task SetMacrosSettingsWithPathAsync(SysModuleReportTable entity)
    {
        var convertInPdf = await FetchConvertInPdfAsync(entity.SysModuleReportId);
        if (convertInPdf)
        {
            var macrosWithPath = await _mediator.Send(
                new PrepareMacrosSettingsWithPathCommand(entity.MacrosSettings!, (Guid)entity.ObjectId!));
            entity.MacrosSettings = macrosWithPath;
        }
    }

    private async Task<bool> FetchConvertInPdfAsync(Guid? sysModuleReportId)
    {
        return await _dbContext.SysModuleReports
            .Where(x => x.Id == sysModuleReportId)
            .Select(x => x.ConvertInPDF)
            .FirstOrDefaultAsync();
    }

    private async Task UpdateReportAsync(Guid? sysModuleReportId)
    {
        var report = await _dbContext.SysModuleReports
            .Where(x => x.Id == sysModuleReportId)
            .FirstOrDefaultAsync();
        if (report != null)
        {
            report.ModifiedOn = _dateTimeService.UtcNow;
            await _dbContext.SaveChangesAsync();
        }
    }
}
