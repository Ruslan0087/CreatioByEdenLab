using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Entities;

public class LotTests
{
    [Theory]
    [InlineData(0,0)]
    [InlineData(1,1)]
    [InlineData(10,10)]
    [InlineData(50,50)]
    [InlineData(51,0)]
    public void ResetAdditionalMultiAccessAmount_Should_WorkCorrectly(int initialValue, int expectedValue)
    {
        // arrange
        var lot = new BtcLot
        {
            AdditionalMultiAccessAmount = initialValue,
        };

        // act
        lot.ResetAdditionalMultiAccessAmount();

        // assert
        lot.AdditionalMultiAccessAmount.Should().Be(expectedValue);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-10, 0)]
    [InlineData(-0.01, 0)]
    [InlineData(100, 100)]
    [InlineData(100.50, 100.50)]
    public void SetLotSumWithDiscount_WorkCorrectly(decimal initialValue, decimal expectedValue)
    {
        // arrange
        var lot = new BtcLot();

        // act
        lot.SetLotSumWithDiscount(initialValue);

        //assert
        lot.BtcLotSumWithDiscount.Should().Be(expectedValue);
    }
}
