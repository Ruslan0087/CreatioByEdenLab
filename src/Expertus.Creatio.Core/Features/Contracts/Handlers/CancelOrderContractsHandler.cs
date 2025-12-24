using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Contracts.Handlers;

public class CancelOrderContractsHandler : IRequestHandler<CancelOrderContractsCommand>
{
    private readonly IDbContext _dbContext;

    public CancelOrderContractsHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(
        CancelOrderContractsCommand command,
        CancellationToken cancellationToken)
    {
        var contractsToCancel = await _dbContext.Contracts
            .Where(x => x.BtcOrderId == command.OrderId &&
                x.StateId == DbConst.Contracts.States.Draft &&
                !x.OrderProducts.Any(y => y.ContractId == x.Id))
            .ToListAsync(cancellationToken);
        foreach (var contract in contractsToCancel)
        {
            contract.StateId = DbConst.Contracts.States.Canceled;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
