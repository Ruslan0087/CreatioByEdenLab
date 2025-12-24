using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Activities.Commands;
using Expertus.Creatio.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Activities.Handlers;

public class ClearSalesDepartmentSellerCurrentActivityHandler
    : IRequestHandler<ClearSalesDepartmentSellerCurrentActivityCommand>
{
    private readonly IDbContext _dbContext;

    public ClearSalesDepartmentSellerCurrentActivityHandler(
        IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(
        ClearSalesDepartmentSellerCurrentActivityCommand command,
        CancellationToken cancellationToken)
    {
        var settingsValue = await _dbContext.SysSettingsValues.FirstOrDefaultAsync(
            x => x.GuidValue == command.ActivityId &&
            x.SysSettings!.Code == SysSettingsConst.SalesDepartmentSellerCurrentActivity,
            cancellationToken);
        settingsValue?.ClearGuidValue();
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
