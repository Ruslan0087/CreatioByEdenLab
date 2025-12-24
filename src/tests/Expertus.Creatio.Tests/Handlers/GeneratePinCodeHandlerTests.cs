using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Features.CodeGeneration.Commands;
using Expertus.Creatio.Core.Features.CodeGeneration.Handlers;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class GeneratePinCodeHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly Mock<IUniqueCodeService> _mockUniqueCodeService = new();
    private readonly GeneratePinCodeHandler _sut;

    public GeneratePinCodeHandlerTests()
    {
        _sut = new GeneratePinCodeHandler(_dbContext, new Mock<IDistributedLock>().Object, _mockUniqueCodeService.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturn_CorrectCode()
    {
        // arrange
        const string expectedCode = "test";
        _mockUniqueCodeService.Setup(x => x.GeneratePinCode()).Returns(expectedCode);

        // act
        var code = await _sut.Handle(new GeneratePinCodeCommand(), CancellationToken.None);

        // assert
        code.Should().Be(expectedCode);
    }

    [Fact]
    public async Task Handle_ShouldAddToDb_NewGeneratedCode()
    {
        // act
        var code = await _sut.Handle(new GeneratePinCodeCommand(), CancellationToken.None);

        // assert
        var pinCodes = await _dbContext.PinCodes.ToListAsync();
        pinCodes.Should().OnlyContain(x => x.BtcPinCode == code);
    }
}
