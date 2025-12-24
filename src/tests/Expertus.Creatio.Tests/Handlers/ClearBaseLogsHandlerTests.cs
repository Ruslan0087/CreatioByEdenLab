using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Logs.Commands;
using Expertus.Creatio.Core.Features.Logs.Handlers;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class ClearBaseLogsHandlerTests
{
    private readonly ClearBaseLogsHandler _sut;
    private readonly Mock<ILogBaseRepository> _mockLogBaseRepository = new();
    private readonly Mock<IDateTimeService> _mockDateTimeService = new();

    public ClearBaseLogsHandlerTests()
    {
        _sut = new ClearBaseLogsHandler(
            _mockLogBaseRepository.Object,
            _mockDateTimeService.Object,
            NullLogger<ClearBaseLogsHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ShouldOnceCall_DeleteOldRecordsAsync_WhenDeletedRecords_LessThanChunkSize()
    {
        var utcNow = DateTime.UtcNow;
        _mockDateTimeService.SetupGet(x => x.UtcNow).Returns(utcNow);
        var expectedDate = utcNow.Date.AddDays(-7);
        _mockLogBaseRepository
            .Setup(x => x.DeleteOldRecordsAsync(expectedDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        await _sut.Handle(new ClearBaseLogsCommand(), CancellationToken.None);

        _mockLogBaseRepository.Verify(
            x => x.DeleteOldRecordsAsync(expectedDate, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
