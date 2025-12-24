using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.PdfService.Commands;

public record class DeleteReportInPdfServiceCommand(Guid ReportId) : IRequest;
