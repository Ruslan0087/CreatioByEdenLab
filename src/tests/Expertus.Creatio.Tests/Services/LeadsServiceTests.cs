using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Services;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Expertus.Creatio.Tests.Services;

public class LeadsServiceTests
{
    private readonly LeadsService _sut;
    private readonly Mock<ILeadsRepository> _mockLeadsRepository = new();
    private readonly Mock<IActivitiesRepository> _mockActivitiesRepository = new();
    private readonly Mock<ISysSettingsService> _mockSysSettingsService = new();
    private readonly Mock<IDateTimeService> _mockDateTimeService = new();

    public LeadsServiceTests()
    {
        _sut = new LeadsService(
            _mockLeadsRepository.Object,
            _mockActivitiesRepository.Object,
            _mockSysSettingsService.Object,
            _mockDateTimeService.Object,
            NullLogger<LeadsService>.Instance);
    }

    [Fact]
    public async Task ArchiveAsync_ShouldPass_CorrectLimitDate()
    {
        const int deactivationPeriod = 100;
        var utcNow = new DateTime(2023, 12, 25);
        var expectedLimitDate = utcNow.AddDays(-deactivationPeriod);
        _mockDateTimeService.SetupGet(x => x.UtcNow)
            .Returns(utcNow);
        _mockSysSettingsService.Setup(x => x.GetValue<int>(SysSettingsConst.BtcNumberDaysDeactivateLeadsAndActivities))
            .Returns(deactivationPeriod);

        await _sut.ArchiveAsync(CancellationToken.None);

        _mockLeadsRepository.Verify(x => x.ArchiveAsync(expectedLimitDate), Times.Once);
        _mockActivitiesRepository.Verify(x => x.ArchiveAsync(expectedLimitDate), Times.Once);
    }
}
