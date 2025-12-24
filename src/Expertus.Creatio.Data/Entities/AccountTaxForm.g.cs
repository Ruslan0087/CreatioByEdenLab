#nullable enable
namespace Expertus.Creatio.Data.Entities;

[System.ComponentModel.DataAnnotations.Schema.Table("account_tax_forms")]
public partial record AccountTaxForm : BaseLookup
{
    public override string ToString() => Name;
}
#nullable disable
