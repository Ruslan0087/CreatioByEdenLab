using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Logs.Commands;
using Expertus.Creatio.Core.Features.Logs.Handlers;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class ClearErrorQueue1CLogsHandlerTests
{
    private readonly ClearErrorQueue1CLogsHandler _sut;
    private readonly Mock<IErrorQueue1CRepository> _mockErrorQueue1CRepository = new();
    private readonly Mock<IDateTimeService> _mockDateTimeService = new();

    public ClearErrorQueue1CLogsHandlerTests()
    {
        _sut = new ClearErrorQueue1CLogsHandler(
            _mockErrorQueue1CRepository.Object,
            _mockDateTimeService.Object,
            NullLogger<ClearErrorQueue1CLogsHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ShouldOnceCall_DeleteOldRecordsAsync_WhenDeletedRecords_LessThanChunkSize()
    {
        var utcNow = DateTime.UtcNow;
        _mockDateTimeService.SetupGet(x => x.UtcNow).Returns(utcNow);
        var expectedDate = utcNow.Date.AddDays(-10);
        _mockErrorQueue1CRepository
            .Setup(x => x.DeleteOldRecordsAsync(expectedDate, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        await _sut.Handle(new ClearErrorQueue1CLogsCommand(), CancellationToken.None);

        _mockErrorQueue1CRepository.Verify(
            x => x.DeleteOldRecordsAsync(expectedDate, It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(10)]
    public async Task Handle_ShouldCall_DeleteOldRecordsAsync_MoreThanOneTimes_WhenRecordsMoreThanChunkSize(int coefficient)
    {
        const int chunkSize = 10000;
        var calls = 0;
        var utcNow = DateTime.UtcNow;
        _mockDateTimeService.SetupGet(x => x.UtcNow).Returns(utcNow);
        var expectedDate = utcNow.Date.AddDays(-10);
        _mockErrorQueue1CRepository
            .Setup(x => x.DeleteOldRecordsAsync(expectedDate, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => ++calls == coefficient ? 1 : chunkSize);

        await _sut.Handle(new ClearErrorQueue1CLogsCommand(), CancellationToken.None);

        _mockErrorQueue1CRepository.Verify(
            x => x.DeleteOldRecordsAsync(expectedDate, It.IsAny<int>(), It.IsAny<CancellationToken>()),
            Times.Exactly(coefficient));
    }
}
