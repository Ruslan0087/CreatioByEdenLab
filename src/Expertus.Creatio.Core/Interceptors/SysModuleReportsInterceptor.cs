using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Edenlab.Creatio.MessageBus;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Contracts.Messages;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class SysModuleReportsInterceptor : BaseEntityInterceptor<SysModuleReport>
{
    private readonly IDbContext _dbContext;
    private readonly IMediator _mediator;
    private readonly ICreatioBus _creatioBus;

    public SysModuleReportsInterceptor(
        IDbContext dbContext,
        IMediator mediator,
        ICreatioBus creatioBus)
    {
        _dbContext = dbContext;
        _mediator = mediator;
        _creatioBus = creatioBus;
    }

    public override async ValueTask BeforeSaveAsync(SysModuleReport entity)
    {
        await SetMacrosSettingsWithPathAsync(entity);
    }

    public override async ValueTask AfterUpdateAsync(SysModuleReport entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        await SendReportAsync(entity);
    }

    public override async ValueTask BeforeDeleteAsync(SysModuleReport entity)
    {
        await DeleteReportAsync(entity);
    }

    private async Task SetMacrosSettingsWithPathAsync(SysModuleReport entity)
    {
        if (entity.ConvertInPDF)
        {
            var entitySchemaUId = entity.SysEntitySchemaId;
            if (entitySchemaUId is null)
            {
                entitySchemaUId = await FetchEntitySchemaUIdAsync(entity.SysModuleId);
            }

            var macrosWithPath = await _mediator.Send(
                new PrepareMacrosSettingsWithPathCommand(entity.MacrosSettings!, (Guid)entitySchemaUId));
            entity.MacrosSettings = macrosWithPath;
        }
    }

    private async Task<Guid?> FetchEntitySchemaUIdAsync(Guid? sysModuleId)
    {
        return await _dbContext.SysModules
            .Where(x => x.Id == sysModuleId)
            .Select(x => x.SysModuleEntity!.SysEntitySchemaUId)
            .FirstOrDefaultAsync();
    }

    private async Task SendReportAsync(SysModuleReport entity)
    {
        if (entity.ConvertInPDF)
        {
            await _creatioBus.Publish(new SysModuleReportMessage(entity.Id));
        }
    }

    private async Task DeleteReportAsync(SysModuleReport entity)
    {
        if (entity.ConvertInPDF)
        {
            var command = new DeleteReportInPdfServiceCommand(entity.Id);
            await _mediator.Send(command);
        }
    }
}
