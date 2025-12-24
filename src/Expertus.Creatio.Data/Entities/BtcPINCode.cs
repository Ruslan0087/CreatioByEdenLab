namespace Expertus.Creatio.Data.Entities;

public partial record BtcPINCode
{
    public static BtcPINCode Create(string pinCode)
    {
        return new BtcPINCode { BtcPinCode = pinCode };
    }
}
