using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Entities;

public class BtcPINCodeTests
{
    [Fact]
    public void Create_ShouldReturn_Entity_WithPinCode()
    {
        // arrange
        const string expectedPinCode = "test";

        // act
        var entity = BtcPINCode.Create(expectedPinCode);

        // assert
        entity.BtcPinCode.Should().Be(expectedPinCode);
    }
}
