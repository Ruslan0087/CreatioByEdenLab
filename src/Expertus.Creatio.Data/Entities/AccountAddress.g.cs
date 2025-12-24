#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record AccountAddress : BaseAddress
{
    public Guid? AccountId { get; set; }
    public string? GPSN { get; set; }
    public string? GPSE { get; set; }
    public string? BtcStreet { get; set; }
    public string? BtcLocality { get; set; }
    public string? BtcHousing { get; set; }
    public string? BtcHouse { get; set; }
    public string? BtcApartment { get; set; }
    public string? BtcCityToStr { get; set; }
    public string? BtcDistrict { get; set; }
    public string? BtcRegionToStr { get; set; }
    public string? BtcCountryToStr { get; set; }
    public string? BtcStreetType { get; set; }
    public Account? Account { get; set; }
}
#nullable disable
