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

public class AccountAddressInterceptor : BaseEntityInterceptor<AccountAddress>
{
    private readonly IDbContext _dbContext;
    private readonly ILocalizationStorage _localizationStorage;

    public AccountAddressInterceptor(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        _localizationStorage = localizationStorage;
    }

    public override async ValueTask BeforeInsertAsync(AccountAddress entity)
    {
        await ValidateAddressTypeAsync(entity);

        await SetCityStringAsync(entity);
        await SetRegionStringAsync(entity);
        await SetCountryStringAsync(entity);

        entity.CombineAddress();
    }

    public override async ValueTask BeforeUpdateAsync(AccountAddress entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(AccountAddress.CityId)))
        {
            await SetCityStringAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(AccountAddress.RegionId)))
        {
            await SetRegionStringAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(AccountAddress.CountryId)))
        {
            await SetCountryStringAsync(entity);
        }

        if (changedProperties.Any(x =>
                x.Property.Name is "RegionId" or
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

    private async Task ValidateAddressTypeAsync(AccountAddress accountAddress)
    {
        var existsAccountAddress = await _dbContext.AccountAddresses.AnyAsync(
            x => x.AccountId == accountAddress.AccountId &&
                 x.AddressTypeId == accountAddress.AddressTypeId);
        if (existsAccountAddress)
        {
            throw new BusinessException(_localizationStorage.Get("validation.account_addresses.duplicate"));
        }
    }

    private async Task SetCityStringAsync(AccountAddress accountAddress)
    {
        var cityName = await _dbContext.Cities
            .Where(x => x.Id == accountAddress.CityId)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();
        accountAddress.BtcCityToStr = cityName;
    }

    private async Task SetRegionStringAsync(AccountAddress accountAddress)
    {
        var regionName = await _dbContext.Regions
            .Where(x => x.Id == accountAddress.RegionId)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();
        accountAddress.BtcRegionToStr = regionName;
    }

    private async Task SetCountryStringAsync(AccountAddress accountAddress)
    {
        var countryName = await _dbContext.Countries
            .Where(x => x.Id == accountAddress.CountryId)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();
        accountAddress.BtcCountryToStr = countryName;
    }
}
