using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.PdfService.Commands;

public record PrepareMacrosSettingsWithPathCommand(string MacrosSettings, Guid EntitySchemaUId) : IRequest<string>;
