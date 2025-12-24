using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.PdfService.Commands;

public record SendOrderDataToPdfServiceCommand(Guid OrderId, Guid ReportId) : IRequest;
