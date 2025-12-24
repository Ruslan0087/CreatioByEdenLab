namespace Expertus.Creatio.Data.Entities;

public partial record City
{
    public void SetCode(int citiesInRegionCount)
    {
        BtcCode = $"C{citiesInRegionCount}";
    }
}
