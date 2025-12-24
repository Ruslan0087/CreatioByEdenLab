#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("print_form_setting_rules")]
public partial record PrintFormSettingRule : BaseEntity
{
    public bool IsVisible { get; set; }
    public bool IsBudgetary { get; set; }
    public bool BooleanDefaultValue { get; set; }
    public Guid PrintFormSettingId { get; set; }
    public Guid? LookupDefaultValue { get; set; }
    public PrintFormSetting? PrintFormSetting { get; set; }
}
#nullable disable
