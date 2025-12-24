using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Features.Licenses.Commands;
using Expertus.Creatio.Core.Features.Licenses.Handlers;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class GenerateLicenseUcdNumberHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly Mock<IUniqueCodeService> _mockUniqueCodeService = new();
    private readonly GenerateLicenseUcdNumberHandler _sut;

    public GenerateLicenseUcdNumberHandlerTests()
    {
        _sut = new GenerateLicenseUcdNumberHandler(
            _dbContext,
            new Mock<IDistributedLock>().Object,
            _mockUniqueCodeService.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturn_CorrectCode()
    {
        // arrange
        const string expectedCode = "test";
        _mockUniqueCodeService.Setup(x => x.GenerateLicenseCode()).Returns(expectedCode);

        // act
        var code = await _sut.Handle(new GenerateLicenseUcdNumberCommand(), CancellationToken.None);

        // assert
        code.Should().Be(expectedCode);
    }

    [Fact]
    public async Task Handle_ShouldAddToDb_NewGeneratedCode()
    {
        // act
        var code = await _sut.Handle(new GenerateLicenseUcdNumberCommand(), CancellationToken.None);

        // assert
        var licenseCodes = await _dbContext.BtcLicenseCodes.ToListAsync();
        licenseCodes.Should().OnlyContain(x => x.BtcCode == code);
    }
}
