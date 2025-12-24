using Expertus.Creatio.Core.Features.Products.Commands;
using Expertus.Creatio.Core.Features.Products.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Handlers;

public class FillBaseUnitFromDefaultsHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly FillProductBaseUnitFromDefaultsHandler _sut;

    public FillBaseUnitFromDefaultsHandlerTests()
    {
        _sut = new FillProductBaseUnitFromDefaultsHandler(_dbContext);
    }

    [Fact]
    public async Task Handle_ShouldCreate_New_ProductUnit_IfNotExists_And_DefaultUnit_Exists()
    {
        var defaultUnitId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var productEntity = new Product()
            {
                Id = productId,
                BtcProductTypeId = DbConst.Products.NomenclatureTypes.Main,
                UnitId = DbConst.Units.Hours
            };

        _dbContext.Setup(productEntity);
        
        _dbContext.Setup(new NomenclatureDefaultMeasureUnitSetting
        {
            Id = defaultUnitId,
            NomenclatureTypeId = DbConst.Products.NomenclatureTypes.Main,
            IsPrimary = true,
            BaseUnitId = DbConst.Units.Hours,
            UnitId = DbConst.Units.Kilograms
        });

        await _sut.Handle(new FillProductBaseUnitFromDefaultsCommand(productEntity),
            CancellationToken.None);

        var isProductUnitExist = await _dbContext.ProductUnits.AnyAsync(x => x.ProductId == productId);
        isProductUnitExist.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldModify_Old_ProductUnit_IfExists_And_DefaultUnit_Exists()
    {
        var defaultUnitId = Guid.NewGuid();
        var productUnitId = Guid.NewGuid();
        var productId = Guid.NewGuid();

        var productEntity = new Product()
        {
            Id = productId,
            BtcProductTypeId = DbConst.Products.NomenclatureTypes.Main,
            UnitId = DbConst.Units.Hours
        };

        _dbContext.Setup(productEntity);

        _dbContext.Setup(new ProductUnit
        {
            Id = productUnitId,
            ProductId = productId,
            UnitId = DbConst.Units.Months,
            IsBase = true
        });

        _dbContext.Setup(new NomenclatureDefaultMeasureUnitSetting
        {
            Id = defaultUnitId,
            NomenclatureTypeId = DbConst.Products.NomenclatureTypes.Main,
            IsPrimary = true,
            BaseUnitId = DbConst.Units.Hours,
            UnitId = DbConst.Units.Kilograms
        });

        await _sut.Handle(new FillProductBaseUnitFromDefaultsCommand(productEntity), CancellationToken.None);

        var modifiedProductUnitId = await _dbContext.ProductUnits
            .Where(x => x.ProductId == productId)
            .Select(x => x.UnitId)
            .FirstOrDefaultAsync();

        modifiedProductUnitId.Should().Be(DbConst.Units.Kilograms);
    }

    [Fact]
    public async Task Handle_ShouldRemove_Old_ProductUnit_IfExists_And_DefaultUnit_NotExists()
    {
        var defaultUnitId = Guid.NewGuid();
        var productUnitId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var productEntity = new Product()
        {
            Id = productId,
            BtcProductTypeId = DbConst.Products.NomenclatureTypes.Main,
            UnitId = DbConst.Units.Kilograms
        };

        _dbContext.Setup(productEntity);

        _dbContext.Setup(new ProductUnit
        {
            Id = productUnitId,
            ProductId = productId,
            UnitId = DbConst.Units.Kilograms,
            IsBase = true
        });

        _dbContext.Setup(new NomenclatureDefaultMeasureUnitSetting
        {
            Id = defaultUnitId,
            NomenclatureTypeId = DbConst.Products.NomenclatureTypes.Main,
            IsPrimary = true,
            BaseUnitId = DbConst.Units.Hours,
            UnitId = DbConst.Units.Kilograms
        });

        await _sut.Handle(new FillProductBaseUnitFromDefaultsCommand(productEntity), CancellationToken.None);

        var isProductUnitExist = await _dbContext.ProductUnits.AnyAsync(x => x.ProductId == productId);
        isProductUnitExist.Should().BeFalse();
    }
}
