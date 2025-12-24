#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("order_print_form_setting_values")]
public partial record OrderPrintFormSettingValue : BaseEntity
{
    public Guid? GuidValue { get; set; }
    public DateTime? DateValue { get; set; }
    public bool BooleanValue { get; set; }
    public Guid SysModuleReportId { get; set; }
    public Guid PrintFormSettingId { get; set; }
    public Guid OrderId { get; set; }
    public SysModuleReport? SysModuleReport { get; set; }
    public PrintFormSetting? PrintFormSetting { get; set; }
    public Order? Order { get; set; }
}
#nullable disable
