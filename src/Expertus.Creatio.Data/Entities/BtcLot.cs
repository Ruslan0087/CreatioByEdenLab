namespace Expertus.Creatio.Data.Entities;

public partial record BtcLot
{
    public ICollection<BtcMainDial> MainDials { get; set; } = null!;

    public bool GetIsGift()
    {
        return BtcActionTypeId == DbConst.Lots.ActionTypes.Gift ||
               BtcActionTypeId == DbConst.Lots.ActionTypes.MonthsForFree ||
               BtcActionTypeId == DbConst.Lots.ActionTypes.DiscountPlusGift;
    }

    public bool GetIsPromoPrice()
    {
        return BtcLotTypeId == DbConst.Lots.Types.PromotionalPrice;
    }

    public void SetOnlineStoreCode(int code)
    {
        OnlineStoreCode = code;
    }

    public void SetBtcPriceList(DateTime dateNow, int currentNumber)
    {
        var currentMonths = string.Format("{0:00}", dateNow.Month);
        var lotNumber = string.Format("{0:000000}", currentNumber + 1);
        BtcPriceList = currentMonths + dateNow.Year.ToString() + lotNumber;
    }

    public void ResetAdditionalMultiAccessAmount()
    {
        if (AdditionalMultiAccessAmount < 0 || AdditionalMultiAccessAmount > 50)
        {
            AdditionalMultiAccessAmount = 0;
        }
    }

    public void Archive()
    {
        BtcArchival = true;
    }

    public void SetLotSumWithDiscount(decimal sumWithDiscount)
    {
        if (sumWithDiscount > 0)
        {
            BtcLotSumWithDiscount = sumWithDiscount;
        }
        else
        {
            BtcLotSumWithDiscount = 0;
        }
    }
}
