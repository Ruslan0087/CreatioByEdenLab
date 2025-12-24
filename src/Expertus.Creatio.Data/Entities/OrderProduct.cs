namespace Expertus.Creatio.Data.Entities;

public partial record OrderProduct
{
    public void SetNumber(int number)
    {
        BtcNumber = number;
    }
}
