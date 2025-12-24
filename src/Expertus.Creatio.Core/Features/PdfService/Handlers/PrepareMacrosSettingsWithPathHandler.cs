using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Expertus.Creatio.Core.Features.PdfService.Models;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Json;
using Terrasoft.Core.Entities;

namespace Expertus.Creatio.Core.Features.PdfService.Handlers;

public class PrepareMacrosSettingsWithPathHandler : IRequestHandler<PrepareMacrosSettingsWithPathCommand, string>
{
    private readonly EntitySchemaManager _entitySchemaManager;

    public PrepareMacrosSettingsWithPathHandler(IUserContext userContext)
    {
        _entitySchemaManager = userContext.Connection.AppConnection.SystemUserConnection.EntitySchemaManager;
    }

    public Task<string> Handle(PrepareMacrosSettingsWithPathCommand request, CancellationToken cancellationToken)
    {
        var entitySchema = _entitySchemaManager.GetInstanceByUId(request.EntitySchemaUId);
        var macros = Json.Deserialize<IEnumerable<MacrosSettings>>(request.MacrosSettings);
        foreach (var macro in macros)
        {
            macro.Path = entitySchema.FindSchemaColumnPathByMetaPath(macro.MetaPath);
        }

        var macrosWithPath = Json.Serialize(macros);
        return Task.FromResult(macrosWithPath);
    }
}
