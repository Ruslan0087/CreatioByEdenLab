using Expertus.Creatio.Core.Services;

namespace Expertus.Creatio.Tests.Services;

public class UniqueCodeServiceTests
{
    private readonly UniqueCodeService _sut = new();

    [Fact]
    public void GenerateLicenseCode_ShouldGenerate_CorrectFormatCode()
    {
        // act
        var code =  _sut.GenerateLicenseCode();

        // assert
        code.Should().MatchRegex("0003-[0-9]{4}-[0-9]{4}-[0-9]{4}-[0-9]{4}-[0-9]{4}");
    }

    [Fact]
    public void GeneratePinCode_ShouldGenerate_CorrectFormatCode()
    {
        // act
        var code = _sut.GeneratePinCode();

        // assert
        code.Should().MatchRegex("[0-9]{4}[0-9]{4}");
    }
}
