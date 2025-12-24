using Expertus.Creatio.Core.Features.Products.Commands;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Expertus.Creatio.Abstractions.Persistence;
using System.Linq;
using Expertus.Creatio.Data.Entities;
using System;
using Unit = MediatR.Unit;
namespace Expertus.Creatio.Core.Features.Products.Handlers;

public class FillProductBaseUnitFromDefaultsHandler : IRequestHandler<FillProductBaseUnitFromDefaultsCommand>
{
    private readonly IDbContext _dbContext;

    public FillProductBaseUnitFromDefaultsHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(FillProductBaseUnitFromDefaultsCommand request, CancellationToken cancellationToken)
    {
        var productDefaultUnit =
            await FetchDefaultUnitAsync(request.Product.BtcProductTypeId!.Value, request.Product.UnitId!.Value);
        var productUnit = await FetchProductUnitAsync(request.Product.Id);

        if (productDefaultUnit is not null)
        {
            if (productUnit is not null)
            {
                productUnit.UpdateDefaultUnit(productDefaultUnit);
            }
            else
            {
                _dbContext.ProductUnits.Add(ProductUnit.CreateDefaultUnit(request.Product.Id, productDefaultUnit));
            }
        }
        else if (productUnit is not null)
        {
            _dbContext.ProductUnits.Remove(productUnit);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<NomenclatureDefaultMeasureUnitSetting?> FetchDefaultUnitAsync(Guid nomenclatureTypeId, Guid unitId)
    {
        var defaultUnit = await _dbContext.NomenclatureDefaultMeasureUnitSettings
            .Where(x => x.NomenclatureTypeId == nomenclatureTypeId
                && x.BaseUnitId == unitId && x.IsPrimary)
            .FirstOrDefaultAsync();

        return defaultUnit;
    }

    private async Task<ProductUnit?> FetchProductUnitAsync(Guid productId)
    {
        return await _dbContext.ProductUnits
            .FirstOrDefaultAsync(x => x.ProductId == productId && x.IsBase);
    }
}
