#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ContactAddress : BaseAddress
{
    public Guid ContactId { get; set; }
    public string? BtcCountryToStr { get; set; }
    public string? BtcRegionToStr { get; set; }
    public string? BtcCityToStr { get; set; }
    public string? BtcStreet { get; set; }
    public string? BtcHouse { get; set; }
    public string? BtcLocality { get; set; }
    public string? BtcHousing { get; set; }
    public string? BtcDistrict { get; set; }
    public string? BtcApartment { get; set; }
    public string? BtcStreetType { get; set; }
    public string? EdlRecipientOrganization { get; set; }
    public string? EdlPostOfficeBox { get; set; }
    public Contact? Contact { get; set; }
}
#nullable disable
