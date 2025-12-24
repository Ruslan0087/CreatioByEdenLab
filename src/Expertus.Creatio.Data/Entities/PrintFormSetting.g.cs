#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("print_form_settings")]
public partial record PrintFormSetting : BaseLookup
{
    public Guid SysModuleReportId { get; set; }
    public SysModuleReport? SysModuleReport { get; set; }

    public override string ToString() => Name;
}
#nullable disable
