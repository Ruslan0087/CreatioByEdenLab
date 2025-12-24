using System.Text;

namespace Expertus.Creatio.Data.Entities;

public partial record ContactAddress
{
    public void CombineAddress()
    {
        var address = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(Zip))
        {
            address.Append(Zip);
        }

        if (!string.IsNullOrWhiteSpace(BtcCountryToStr))
        {
            address.Append(", " + BtcCountryToStr);
        }

        if (!string.IsNullOrWhiteSpace(BtcRegionToStr))
        {
            address.Append(", " + BtcRegionToStr);
        }

        if (!string.IsNullOrWhiteSpace(BtcDistrict))
        {
            address.Append(", " + BtcDistrict);
        }

        if (!string.IsNullOrWhiteSpace(BtcCityToStr))
        {
            address.Append(", " + BtcCityToStr);
        }

        if (!string.IsNullOrWhiteSpace(BtcLocality))
        {
            address.Append(", " + BtcLocality);
        }

        if (!string.IsNullOrWhiteSpace(BtcStreet))
        {
            address.Append(", " + BtcStreet);
        }

        if (!string.IsNullOrWhiteSpace(BtcHouse))
        {
            address.Append(", " + BtcHouse);
        }

        if (!string.IsNullOrWhiteSpace(BtcHousing))
        {
            address.Append(", " + BtcHousing);
        }

        if (!string.IsNullOrWhiteSpace(BtcApartment))
        {
            address.Append(", " + BtcApartment);
        }

        Address = address.ToString();
    }
}
