using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Logs.Commands;
using Expertus.Creatio.Core.Features.Logs.Handlers;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class ClearSTLogsHandlerTests
{
    private readonly ClearSTLogsHandler _sut;
    private readonly Mock<ISTLogRepository> _mockSTLogRepository = new();
    private readonly Mock<IDateTimeService> _mockDateTimeService = new();

    public ClearSTLogsHandlerTests()
    {
        _sut = new ClearSTLogsHandler(
            _mockSTLogRepository.Object,
            _mockDateTimeService.Object,
            NullLogger<ClearSTLogsHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ShouldOnceCall_DeleteOldRecordsAsync_WhenDeletedRecords_LessThanChunkSize()
    {
        var utcNow = DateTime.UtcNow;
        _mockDateTimeService.SetupGet(x => x.UtcNow).Returns(utcNow);
        var expectedDate = utcNow.Date.AddDays(-7);
        _mockSTLogRepository
            .Setup(x => x.DeleteOldRecordsAsync(expectedDate, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        await _sut.Handle(new ClearSTLogsCommand(), CancellationToken.None);

        _mockSTLogRepository.Verify(
            x => x.DeleteOldRecordsAsync(expectedDate, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
