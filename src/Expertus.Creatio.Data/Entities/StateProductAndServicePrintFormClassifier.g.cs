#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("state_product_and_service_print_form_classifier")]
public partial record StateProductAndServicePrintFormClassifier : BaseEntity
{
    public Guid SysModuleReportId { get; set; }
    public Guid ProductClassifierId { get; set; }
    public SysModuleReport? SysModuleReport { get; set; }
    public StateProductAndServiceClassifier? ProductClassifier { get; set; }
}
#nullable disable
