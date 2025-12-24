namespace Expertus.Creatio.Data.Entities;

public partial record ProductUnit
{
    public void UpdateDefaultUnit(NomenclatureDefaultMeasureUnitSetting defaultSetting)
    {
        UnitId = defaultSetting.UnitId;
        NumberOfBaseUnits = defaultSetting.Coefficient;
    }

    public static ProductUnit CreateDefaultUnit(Guid productId, NomenclatureDefaultMeasureUnitSetting defaultSetting)
    {
        return new ProductUnit()
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            IsBase = true,
            UnitId = defaultSetting.UnitId,
            NumberOfBaseUnits = defaultSetting.Coefficient
        };
    }
}
