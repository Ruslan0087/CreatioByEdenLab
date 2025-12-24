namespace Expertus.Creatio.Data.Entities;

public partial record BtcMainDial
{
    public void SetInterval()
    {
        var interval = BtcPeriod + BtcPeriodPlus;
        if (interval > 0)
        {
            BtcInterval = interval;
        }
        else
        {
            BtcInterval = 0;
        }
    }

    public void SetPDV(Guid? pdvId)
    {
        BtcPDVId = pdvId;
    }

    public void SetComponentAccessCode(string? code, string? priceList)
    {
        BtcComponentAccessCode = $"{code};{priceList}";
    }

    public void SetDiscountPercentage()
    {
        var discountPercentage = BtcDiscountPercentage;
        decimal discountSum = 0;
        if (BtcOldPrice != BtcPriceWithPDV && BtcNacinca1 == 0 && BtcDiscountPercentage == 0)
        {
            var differentPrice = BtcOldPrice - BtcPriceWithPDV;
            if (differentPrice > 0)
            {
                discountPercentage = (int)((differentPrice * 100) / BtcOldPrice);
            }
        }

        if (discountPercentage != 0)
        {
            discountSum = (BtcOldPrice / 100) * BtcDiscountPercentage;
        }

        if (discountPercentage == 0 && BtcDiscountSum != 0)
        {
            discountSum = BtcDiscountSum;
            BtcDiscountPercentage = (int)(discountSum / (BtcOldPrice / 100));
        }

        if (BtcOldPrice != 0)
        {
            decimal markupSum = 0;
            if (BtcNacinca1 != 0)
            {
                markupSum = (BtcOldPrice / 100) * BtcNacinca1;
            }
            else
            {
                markupSum = BtcNacinca2;
            }

            var priceWithVAT = BtcOldPrice - discountSum + markupSum;
            if (discountSum == 0 && markupSum == 0)
            {
                var checkSingResult = BtcOldPrice - priceWithVAT;
                if (checkSingResult > 0)
                {
                    discountSum = checkSingResult;
                }
            }

            var calcDivForDiscount = (BtcOldPrice - discountSum) / BtcOldPrice;
            BtcDiscountPercentage = (int)((1 - calcDivForDiscount) * 100);
        }
    }

    public void SetSumPDVBeforeSave(double pdvValue)
    {
        if (pdvValue != 0)
        {
            decimal discountSum = 0;
            var nacinca2 = (BtcOldPrice / 100) * BtcNacinca1;
            if (BtcDiscountSum != 0)
            {
                discountSum = BtcDiscountSum;
            }
            else
            {
                discountSum = (BtcOldPrice / 100) * BtcDiscountPercentage;
            }

            var priceWithPdv = BtcOldPrice - discountSum + nacinca2;
            BtcSumPDV = (decimal)((double)priceWithPdv * pdvValue / (100 + pdvValue));
        }
        else
        {
            BtcSumPDV = (decimal)pdvValue;
        }
    }

    public void SetSumPDVBeforeInsert(double pdvValue)
    {
        var priceWithPDV = CalculatePriceWithPDVWithDiscountSumAndNacinca();
        BtcSumPDV = (decimal)((double)priceWithPDV * pdvValue / (100 + pdvValue));
    }

    public void SetPriceWithPDVBeforeSave()
    {
        var nacinca2 = (BtcOldPrice / 100) * BtcNacinca1;
        var discountSum = (BtcOldPrice / 100) * BtcDiscountPercentage;
        BtcPriceWithPDV = BtcOldPrice - discountSum + nacinca2;
    }

    public void SetPriceWithPDVBeforeInsert()
    {
        var priceWithPDV = CalculatePriceWithPDVWithDiscountSumAndNacinca();
        if (priceWithPDV > 0)
        {
            BtcPriceWithPDV = priceWithPDV;
        }
        else
        {
            BtcPriceWithPDV = 0;
        }
    }

    private decimal CalculatePriceWithPDVWithDiscountSumAndNacinca()
    {
        decimal discountSum = 0;
        decimal nacinca2 = 0;
        if (BtcDiscountSum != 0)
        {
            return BtcOldPrice - BtcDiscountSum;
        }

        if (BtcDiscountPercentage != 0)
        {
            discountSum = (BtcOldPrice / 100) * BtcDiscountPercentage;
        }
        else
        {
            discountSum = BtcDiscountSum;
        }

        if (BtcNacinca1 != 0)
        {
            nacinca2 = (BtcOldPrice / 100) * BtcNacinca1;
        }
        else
        {
            nacinca2 = BtcNacinca2;
        }

        return BtcOldPrice - discountSum + nacinca2;
    }

    public void SetDiscountSum()
    {
        if (BtcDiscountSum == 0 && BtcDiscountPercentage != 0)
        {
            BtcDiscountSum = BtcOldPrice * BtcDiscountPercentage / 100;
        }
    }
}
