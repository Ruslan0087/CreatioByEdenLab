using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class ContactAddressInterceptor : BaseEntityInterceptor<ContactAddress>
{
    private readonly IDbContext _dbContext;
    private readonly ILocalizationStorage _localizationStorage;

    public ContactAddressInterceptor(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        _localizationStorage = localizationStorage;
    }

    public override async ValueTask BeforeInsertAsync(ContactAddress entity)
    {
        await ValidateAddressTypeAsync(entity);

        await SetCityStringAsync(entity);
        await SetRegionStringAsync(entity);
        await SetCountryStringAsync(entity);

        entity.CombineAddress();
    }

    public override async ValueTask BeforeUpdateAsync(ContactAddress entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(ContactAddress.CityId)))
        {
            await SetCityStringAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(ContactAddress.RegionId)))
        {
            await SetRegionStringAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(ContactAddress.CountryId)))
        {
            await SetCountryStringAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name is
                "RegionId" or
                "CityId" or
                "Zip" or
                "BtcDistrict" or
                "BtcLocality" or
                "CountryId" or
                "BtcStreet" or
                "BtcHouse" or
                "BtcHousing" or
                "BtcApartment"))
        {
            entity.CombineAddress();
        }
    }

    private async Task SetCityStringAsync(ContactAddress contactAddress)
    {
        var cityName = await _dbContext.Cities
            .Where(x => x.Id == contactAddress.CityId)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();
        contactAddress.BtcCityToStr = cityName;
    }

    private async Task SetRegionStringAsync(ContactAddress contactAddress)
    {
        var regionName = await _dbContext.Regions
            .Where(x => x.Id == contactAddress.RegionId)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();
        contactAddress.BtcRegionToStr = regionName;
    }

    private async Task SetCountryStringAsync(ContactAddress contactAddress)
    {
        var countryName = await _dbContext.Countries
            .Where(x => x.Id == contactAddress.CountryId)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();
        contactAddress.BtcCountryToStr = countryName;
    }

    private async Task ValidateAddressTypeAsync(ContactAddress contactAddress)
    {
        var existsContactAddress = await _dbContext.ContactAddresses.AnyAsync(
            x => x.ContactId == contactAddress.ContactId &&
                 x.AddressTypeId == contactAddress.AddressTypeId);
        if (existsContactAddress)
        {
            throw new BusinessException(_localizationStorage.Get("validation.contact_addresses.duplicate"));
        }
    }
}
