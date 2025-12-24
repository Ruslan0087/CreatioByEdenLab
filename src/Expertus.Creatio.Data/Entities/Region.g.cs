#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Region : BaseLookup
{
    public Guid? CountryId { get; set; }
    public Guid? TimeZoneId { get; set; }
    public string? Code { get; set; }
    public string? BtcGuid1C { get; set; }
    public Country? Country { get; set; }
    public TimeZone? TimeZone { get; set; }

    public override string ToString() => Name;
}
#nullable disable
