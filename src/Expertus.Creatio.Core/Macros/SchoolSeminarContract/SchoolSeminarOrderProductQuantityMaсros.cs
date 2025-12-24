using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SchoolSeminarContract;

[Macros("SchoolSeminarOrderProductQuantity")]
public class SchoolSeminarOrderProductQuantityMaсros : IMacros
{
    private readonly IDbContext _dbContext;

    public SchoolSeminarOrderProductQuantityMaсros(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public virtual async Task<string> GetValueAsync(object value, string[] arguments)
    {
        var recordId = new Guid((string)value);
        var format = $"F{arguments[0]}";
        var orderProductQuantity = await FetchOrderProductQuantityAsync(recordId);

        return orderProductQuantity.ToString(format) ?? string.Empty;
    }

    private async Task<decimal> FetchOrderProductQuantityAsync(Guid recordId)
    {
        return await _dbContext.OrderProducts
            .Where(x => x.Id == recordId)
            .Select(x => x.Quantity)
            .FirstOrDefaultAsync();
    }
}
