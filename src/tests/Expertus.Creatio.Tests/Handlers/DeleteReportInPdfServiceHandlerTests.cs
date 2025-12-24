using Expertus.Creatio.Abstractions.Clients.PdfService;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Expertus.Creatio.Core.Features.PdfService.Handlers;
using Microsoft.Extensions.Logging;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class DeleteReportInPdfServiceHandlerTests
{
    private readonly Mock<IPdfServiceClient> _pdfServiceClientMock;
    private readonly DeleteReportInPdfServiceHandler _sut;
    private readonly Mock<ILogger<DeleteReportInPdfServiceHandler>> _loggerMock;

    public DeleteReportInPdfServiceHandlerTests()
    {
        _pdfServiceClientMock = new Mock<IPdfServiceClient>();
        _loggerMock = new Mock<ILogger<DeleteReportInPdfServiceHandler>>();
        _sut = new DeleteReportInPdfServiceHandler(_pdfServiceClientMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task HandleAsync_ShouldCallDeleteReportAsync()
    {
        var reportId = Guid.NewGuid();
        var command = new DeleteReportInPdfServiceCommand(reportId);

        await _sut.Handle(command, CancellationToken.None);

        _pdfServiceClientMock.Verify(x => x.DeleteReportAsync(reportId), Times.Once);
    }
}
