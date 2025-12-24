#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record AccountOwnership : BaseLookup
{
    public Guid? CountryId { get; set; }
    public Country? Country { get; set; }

    public override string ToString() => Name;
}
#nullable disable
