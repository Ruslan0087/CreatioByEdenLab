using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Handlers;
public class SetBtcPriceListEntityTests
{

    [Fact]
    public void SetBtcPriceList_With_Reset_SysSettings()
    {
        var btcLot = new BtcLot();
        var currentDate = new DateTime(2024, 2, 1);
        var currentLotNumber = 0;
        var expectedBtcPriceList = $"022024{1:000000}";

        btcLot.SetBtcPriceList(currentDate, currentLotNumber);

        btcLot.BtcPriceList.Should().Be(expectedBtcPriceList);
    }
}
