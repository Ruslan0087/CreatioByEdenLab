using Expertus.Creatio.Abstractions.Clients.PdfService;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.PdfService.Handlers;

public class DeleteReportInPdfServiceHandler : IRequestHandler<DeleteReportInPdfServiceCommand>
{
    private readonly IPdfServiceClient _pdfServiceClient;
    private readonly ILogger<DeleteReportInPdfServiceHandler> _logger;

    public DeleteReportInPdfServiceHandler(
        IPdfServiceClient pdfServiceClient,
        ILogger<DeleteReportInPdfServiceHandler> logger)
    {
        _pdfServiceClient = pdfServiceClient;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteReportInPdfServiceCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting report with Id {@ReportId} from Pdf service started", request.ReportId);
        await _pdfServiceClient.DeleteReportAsync(request.ReportId);
        return Unit.Value;
    }
}
