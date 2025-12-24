using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Entities;

public class MainDialTests
{
    [Theory]
    [InlineData(0, 10, 10)]
    [InlineData(10, 0, 10)]
    [InlineData(10, 10, 20)]
    [InlineData(-1, 0, 0)]
    [InlineData(0, -1, 0)]
    [InlineData(0, 0, 0)]
    public void SetInterval_Should_WorkCorrectly(int initialPeriod, int initialPeriodPlus, int expectedValue)
    {
        // arrange
        var mainDial = new BtcMainDial
        {
            BtcPeriod = initialPeriod,
            BtcPeriodPlus = initialPeriodPlus,
        };

        // act
        mainDial.SetInterval();

        // assert
        mainDial.BtcInterval.Should().Be(expectedValue);
    }

    [Theory]
    [InlineData("ABC", "QWE", "ABC;QWE")]
    [InlineData("", "123", ";123")]
    [InlineData("456", "", "456;")]
    [InlineData("", "", ";")]
    public void SetComponentAccessCode_Should_WorkCorrectly(string? initialCode, string? initialPriceListm, string exectedValue)
    {
        // arrange
        var mainDial = new BtcMainDial();

        // act
        mainDial.SetComponentAccessCode(initialCode, initialPriceListm);

        // assert
        mainDial.BtcComponentAccessCode.Should().Be(exectedValue);
    }

    [Theory]
    [InlineData(100, 90, 0, 0, 0, 0, 0)]
    [InlineData(100, 100, 0, 10, 0, 0, 10)]
    [InlineData(200, 200, 20, 0, 5, 0, 20)]
    [InlineData(0, 0, 15, 0, 0, 0, 15)]
    [InlineData(100, 100, 0, 0, 0, 0, 0)]
    [InlineData(150, 150, 0, 15, 0, 10, 10)]
    [InlineData(200, 150, 5, 0, 0, 0, 5)]
    [InlineData(100, 80, 0, 0, 0, 0, 0)]
    public void SetDiscountPercentage_Should_WorkCorrectly(
            double initialOldPrice,
            double initialPriceWithPDV,
            int initialDiscount,
            double initialDiscountSum,
            double initialMarkupPercentage,
            double initialMarkupSum,
            int expectedDiscount)
    {
        // arrange
        var dial = new BtcMainDial
        {
            BtcOldPrice = (decimal)initialOldPrice,
            BtcPriceWithPDV = (decimal)initialPriceWithPDV,
            BtcDiscountPercentage = initialDiscount,
            BtcDiscountSum = (decimal)initialDiscountSum,
            BtcNacinca1 = (int)initialMarkupPercentage,
            BtcNacinca2 = (decimal)initialMarkupSum
        };

        // act
        dial.SetDiscountPercentage();

        // assert
        dial.BtcDiscountPercentage.Should().Be(expectedDiscount);
    }

    [Fact]
    public void SetPriceWithPDVBeforeSave_WorkCorrectly()
    {
        // arrange
        var mainDial = new BtcMainDial
        {
            BtcOldPrice = 1000,
            BtcDiscountPercentage = 10,
            BtcNacinca1 = 20
        };

        // act
        mainDial.SetPriceWithPDVBeforeSave();

        // assert
        mainDial.BtcPriceWithPDV.Should().Be(1100);
    }


    [Theory]
    [InlineData(1000, 0, 150, 0, 50, 850)]
    [InlineData(1000, 10, 0, 0, 50, 950)]
    [InlineData(1000, 0, 0, 10, 0, 1100)]
    [InlineData(1000, 15, 0, 20, 0, 1050)]
    [InlineData(500, 5, 0, 0, 25, 500)]
    [InlineData(750, 0, 50, 15, 30, 700)]
    [InlineData(1000, 0, 0, 0, 0, 1000)]
    [InlineData(0, 0, 0, 0, 0, 0)]
    [InlineData(0, 100, 10, 10, 10, 0)]
    public void SetPriceWithPDVBeforeInsert_WithFallbacks_WorkCorrectly(
        decimal oldPrice,
        int discountPercentage,
        decimal discountSum,
        int nacinca1,
        decimal nacinca2,
        decimal expectedPriceWithPDV

        )
    {
        // arrange
        var mainDial = new BtcMainDial
        {
            BtcOldPrice = oldPrice,
            BtcDiscountPercentage = discountPercentage,
            BtcDiscountSum = discountSum,
            BtcNacinca1 = nacinca1,
            BtcNacinca2 = nacinca2
        };

        // act
        mainDial.SetPriceWithPDVBeforeInsert();

        // assert
        mainDial.BtcPriceWithPDV.Should().Be(expectedPriceWithPDV);
    }

    [Fact]
    public void SetSumPDVBeforeSave_WithValidPdv_WorkCorrectly()
    {
        // arrange
        var mainDial = new BtcMainDial
        {
            BtcOldPrice = 1000,
            BtcDiscountPercentage = 10,
            BtcNacinca1 = 20
        };

        // act
        mainDial.SetSumPDVBeforeSave(20);

        // assert
        var basePrice = 1000 - 100 + 200;
        var expected = (decimal)((double)basePrice * 20 / 120);
        Assert.Equal(expected, mainDial.BtcSumPDV, 2);
    }

    [Theory]
    [InlineData(1000, 0, 200, 0, 100, 20, 133.33)]
    [InlineData(1000, 10, 0, 0, 50, 20, 158.33)]
    [InlineData(1000, 0, 0, 10, 0, 20, 183.33)]
    [InlineData(500, 0, 50, 0, 25, 20, 75.00)]
    [InlineData(1000, 0, 0, 0, 0, 20, 166.67)]
    public void SetSumPDVBeforeInsert_WithFallbacks_WorkCorrectly(
        decimal oldPrice,
        int discountPercentage,
        decimal discountSum,
        int nacinca1,
        decimal nacinca2,
        double pdvValue,
        decimal expectedPDV)
    {
        // arrange
        var mainDial = new BtcMainDial
        {
            BtcOldPrice = oldPrice,
            BtcDiscountPercentage = discountPercentage,
            BtcDiscountSum = discountSum,
            BtcNacinca1 = nacinca1,
            BtcNacinca2 = nacinca2
        };

        // act
        mainDial.SetSumPDVBeforeInsert(pdvValue);

        // assert
        Assert.Equal(expectedPDV, mainDial.BtcSumPDV, 2);
    }

    [Fact]
    public void SetSumPDVBeforeSave_WithZeroPdv_SetsZero()
    {
        // arrange
        var mainDial = new BtcMainDial();

        // act
        mainDial.SetSumPDVBeforeSave(0);

        // assert
        mainDial.BtcSumPDV.Should().Be(0);
    }
}
