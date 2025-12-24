using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Core.Features.Products.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class ProductsInterceptor : BaseEntityInterceptor<Product>
{
    private readonly IMediator _mediator;

    public ProductsInterceptor(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    public override async ValueTask AfterUpdateAsync(Product entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name.In(nameof(Product.BtcProductTypeId), nameof(Product.UnitId))))
        {
            await FillBaseUnitFromDefaultsAsync(entity);
        }
    }

    public override async ValueTask AfterInsertAsync(Product entity)
    {
        await FillBaseUnitFromDefaultsAsync(entity);
    }

    public override async ValueTask BeforeInsertAsync(Product entity)
    {
        await GenerateCodeAsync(entity);
        await SetBtcNomenclatureCodeAsync(entity);
    }

    private async Task GenerateCodeAsync(Product entity)
    {
        if (entity.EdlOnlineStoreCode != default)
        {
            return;
        }

        var code = await _mediator.Send(new GenerateProductOnlineStoreCodeCommand());
        entity.SetOnlineStoreCode(code);
    }

    private async Task SetBtcNomenclatureCodeAsync(Product entity)
    {
        if (entity.CategoryId == DbConst.Products.Categories.Nomenclature)
        {
            var code = await _mediator.Send(new GenerateBtcNomenclatureCodeCommand(entity.BtcNomenclatureCode));
            entity.SetBtcNomenclatureCode(code);
        }
    }

    private async Task FillBaseUnitFromDefaultsAsync(Product entity)
    {
        if (entity.BtcProductTypeId is not null && entity.UnitId is not null)
        {
            await _mediator.Send(
                new FillProductBaseUnitFromDefaultsCommand(entity));
        }
    }
}
