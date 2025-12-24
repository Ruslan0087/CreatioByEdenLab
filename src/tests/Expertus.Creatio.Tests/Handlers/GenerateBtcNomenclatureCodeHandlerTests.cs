using Expertus.Creatio.Core.Features.Products.Commands;
using Expertus.Creatio.Core.Features.Products.Handlers;
using Expertus.Creatio.Data.Entities;


namespace Expertus.Creatio.Tests.Handlers;

public class GenerateBtcNomenclatureCodeHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly GenerateBtcNomenclatureCodeHandler _handler;
    private readonly Random _random = new();

    public GenerateBtcNomenclatureCodeHandlerTests()
    {
        _handler = new GenerateBtcNomenclatureCodeHandler(_dbContext);
    }

    [Fact]
    public async Task HandleAsync_WhenCodeExists_ShouldGenerateNewUniqueCode()
    {
        var existingCode = "N000000001";
        _dbContext.Products.Add(new Product
        {
            BtcNomenclatureCode = existingCode
        });
        await _dbContext.SaveChangesAsync();

        var result = await _handler.Handle(new GenerateBtcNomenclatureCodeCommand(existingCode), CancellationToken.None);

        Assert.NotNull(result);
        Assert.StartsWith("N", result);
        Assert.NotEqual(existingCode, result);
    }

    [Fact]
    public async Task HandleAsync_WhenCodeIsUnique_ShouldReturnTheSameCode()
    {
        var uniqueCode = "N" + _random.Next(1, 999999999).ToString("D9");

        var result = await _handler.Handle(new GenerateBtcNomenclatureCodeCommand(uniqueCode), CancellationToken.None);

        Assert.False(await _dbContext.Products.AnyAsync(p => p.BtcNomenclatureCode == uniqueCode));
        Assert.Equal(uniqueCode, result);
    }

    [Fact]
    public async Task HandleAsync_WhenGeneratedCodeExists_ShouldRetryAndGenerateNewCode()
    {
        var existingCode = "N000000001";
        var secondExistingCode = "N000000002";
        _dbContext.Products.Add(new Product
        { 
            BtcNomenclatureCode = existingCode 
        });
        _dbContext.Products.Add(new Product
        { 
            BtcNomenclatureCode = secondExistingCode 
        });
        await _dbContext.SaveChangesAsync();

        var result = await _handler.Handle(new GenerateBtcNomenclatureCodeCommand(null), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEqual(existingCode, result);
        Assert.NotEqual(secondExistingCode, result);
        Assert.StartsWith("N", result);
    }

    [Fact]
    public async Task HandleAsync_WhenCodeIsNull_ShouldGenerateNewCode()
    {
        var result = await _handler.Handle(new GenerateBtcNomenclatureCodeCommand(null), CancellationToken.None);

        Assert.NotNull(result);
        Assert.StartsWith("N", result);
    }
}
