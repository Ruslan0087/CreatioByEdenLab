#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("state_product_and_service_classifier")]
public partial record StateProductAndServiceClassifier : BaseLookup
{
    public string? Code { get; set; }
    public override string ToString() => Name;
}
#nullable disable
