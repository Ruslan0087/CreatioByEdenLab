namespace Expertus.Creatio.Data.Entities;

public partial record NomenclatureDefaultMeasureUnitSetting
{
    public void SetDefaultCoefficient()
    {
        Coefficient = IsPrimary ? 1m : 0m;
    }
}
