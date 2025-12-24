#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("nomenclature_default_measure_unit_setting")]
public partial record NomenclatureDefaultMeasureUnitSetting : BaseLookup
{
    public decimal Coefficient { get; set; }
    public Guid? BaseUnitId { get; set; }
    public Guid? NomenclatureTypeId { get; set; }
    public Guid? UnitId { get; set; }
    public bool IsPrimary { get; set; }
    public Unit? BaseUnit { get; set; }
    public BtcProductType2Look? NomenclatureType { get; set; }
    public Unit? Unit { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
