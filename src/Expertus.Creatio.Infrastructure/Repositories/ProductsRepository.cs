using Dapper;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Infrastructure.Persistence;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly ExpertusDbContext _dbContext;

    public ProductsRepository(
        ExpertusDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid?> GetProductDirectionIdAsync(Guid id)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string sql = @"SELECT ""BtcGoodsId"" FROM public.""Product"" WHERE ""Id"" = @id";
        return await dbConnection.QueryFirstOrDefaultAsync<Guid?>(sql, new { id });
    }
}
