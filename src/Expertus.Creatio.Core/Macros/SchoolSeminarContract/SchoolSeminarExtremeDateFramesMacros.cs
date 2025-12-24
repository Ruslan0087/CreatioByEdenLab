using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SchoolSeminarContract;

[Macros("SchoolSeminarExtremeDateFrames")]
public class SchoolSeminarExtremeDateFramesMacros : IMacros
{
    private readonly IDbContext _dbContext;

    public SchoolSeminarExtremeDateFramesMacros(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public virtual async Task<string> GetValueAsync(object value, string[] arguments)
    {
        var recordId = new Guid((string)value);

        return arguments[0] switch
        {
            "start" => (await FetchEarliestStartDateAsync(recordId))?.ToString("dd.MM.yyyy") ?? string.Empty,
            "end" => (await FetchLatestEndDateAsync(recordId))?.ToString("dd.MM.yyyy") ?? string.Empty,
            _ => string.Empty
        };
    }

    private async Task<DateTime?> FetchEarliestStartDateAsync(Guid id)
    {
        return await _dbContext.OrderProducts
            .Where(x => x.OrderId == id)
            .OrderBy(x => x.BtcDateStart)
            .Select(x => x.BtcDateStart)
            .FirstOrDefaultAsync();
    }

    private async Task<DateTime?> FetchLatestEndDateAsync(Guid id)
    {
        return await _dbContext.OrderProducts
            .Where(x => x.OrderId == id)
            .OrderByDescending(x => x.BtcDateFinish)
            .Select(x => x.BtcDateFinish)
            .FirstOrDefaultAsync();
    }
}
