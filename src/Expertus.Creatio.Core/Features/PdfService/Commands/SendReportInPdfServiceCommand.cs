using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.PdfService.Commands;

public record SendReportInPdfServiceCommand(Guid Id) : IRequest;
