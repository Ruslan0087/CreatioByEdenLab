#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record City : BaseLookup
{
    public Guid? CountryId { get; set; }
    public Guid? RegionId { get; set; }
    public Guid? TimeZoneId { get; set; }
    public string? BtcGuid1C { get; set; }
    public string? BtcCode { get; set; }
    public Country? Country { get; set; }
    public Region? Region { get; set; }
    public TimeZone? TimeZone { get; set; }

    public override string ToString() => Name;
}
#nullable disable
