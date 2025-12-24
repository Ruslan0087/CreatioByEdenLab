using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class MainDialsInterceptor : BaseEntityInterceptor<BtcMainDial>
{
    private readonly IDbContext _dbContext;

    public MainDialsInterceptor(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public override async ValueTask BeforeSaveAsync(BtcMainDial entity)
    {
        entity.BtcPriceWithPDV = Math.Round(entity.BtcPriceWithPDV, MidpointRounding.AwayFromZero);
        entity.BtcDiscountSum = Math.Round(entity.BtcDiscountSum, MidpointRounding.AwayFromZero);
        await SetSumPDVABeforeSaveAsync(entity);
    }

    public override async ValueTask BeforeInsertAsync(BtcMainDial entity)
    {
        entity.SetInterval();
        entity.SetDiscountPercentage();
        entity.SetPriceWithPDVBeforeInsert();
        await SetPDVAsync(entity);
        await SetComponentAccessCodeAsync(entity);
        await SetSumPDVABeforeInsertAsync(entity);
        SetDiscountSum(entity);
    }

    public override async ValueTask AfterSaveAsync(BtcMainDial entity)
    {
        await SetLotSumWithDiscountAsync(entity);
    }

    private async Task SetPDVAsync(BtcMainDial entity)
    {
        if (entity.BtcNomenclatureId is not null)
        {
            var productVatId = await _dbContext.Products
                .Where(x => x.Id == entity.BtcNomenclatureId)
                .Select(x => x.BtcVATId)
                .FirstOrDefaultAsync();

            if (productVatId is not null)
            {
                entity.SetPDV(productVatId);
            }
        }
    }

    private async Task SetComponentAccessCodeAsync(BtcMainDial entity)
    {
        if (entity.BtcNomenclatureId is not null && entity.BtcLotVNaboreId is not null)
        {
            var productCode = await _dbContext.Products
                .Where(x => x.Id == entity.BtcNomenclatureId)
                .Select(x => x.BtcLeadProduct!.Code)
                .FirstOrDefaultAsync();

            var lotPriceList = await _dbContext.Lots
                .Where(x => x.Id == entity.BtcLotVNaboreId)
                .Select(x => x.BtcPriceList)
                .FirstOrDefaultAsync();

            entity.SetComponentAccessCode(productCode, lotPriceList);
        }
    }

    private async Task SetSumPDVABeforeSaveAsync(BtcMainDial entity)
    {
        var pdvValue = await FindVATAsync(entity);
        entity.SetSumPDVBeforeSave(pdvValue);
    }

    private async Task SetSumPDVABeforeInsertAsync(BtcMainDial entity)
    {
        var pdvValue = await FindVATAsync(entity);
        entity.SetSumPDVBeforeInsert(pdvValue);
    }

    private async Task<int> FindVATAsync(BtcMainDial entity)
    {
        return await _dbContext.VATs
            .Where(x => x.Id == entity.BtcPDVId)
            .Select(x => x.BtcVATValue)
            .FirstOrDefaultAsync();
    }

    private async Task SetLotSumWithDiscountAsync(BtcMainDial entity)
    {
        var lot = await FindLotAsync(entity);
        if (lot is null)
        {
            return;
        }

        var lotProductList = await FindLotProductListAsync(lot);
        var sumWithDiscount = lotProductList.Sum(x => x.BtcPriceWithPDV);

        lot.SetLotSumWithDiscount(sumWithDiscount);
        await _dbContext.SaveChangesAsync();
    }

    private async Task<BtcLot?> FindLotAsync(BtcMainDial entity)
    {
        return await _dbContext.Lots
            .FirstOrDefaultAsync(x => x.Id == entity.BtcLotVNaboreId);
    }

    private async Task<List<BtcMainDial>> FindLotProductListAsync(BtcLot lot)
    {
        return await _dbContext.MainDials.Where(x => x.BtcLotVNaboreId == lot.Id)
            .ToListAsync();
    }

    private void SetDiscountSum(BtcMainDial entity)
    {
        if (entity.BtcNomenclatureId is not null)
        {
            entity.SetDiscountSum();
        }
    }
}
