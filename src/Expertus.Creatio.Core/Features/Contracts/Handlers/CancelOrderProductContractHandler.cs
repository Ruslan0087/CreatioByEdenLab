using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Contracts.Handlers;

public class CancelOrderProductContractHandler : IRequestHandler<CancelOrderProductContractCommand>
{
    private readonly IDbContext _dbContext;

    public CancelOrderProductContractHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(
        CancelOrderProductContractCommand command,
        CancellationToken cancellationToken)
    {
        var existsOrderProduct = await _dbContext.OrderProducts
            .AnyAsync(x => x.ContractId == command.ContractId, cancellationToken);
        if (existsOrderProduct)
        {
            return Unit.Value;
        }

        var contract = await _dbContext.Contracts.FindAsync(command.ContractId, cancellationToken);
        contract!.StateId = DbConst.Contracts.States.Canceled;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
