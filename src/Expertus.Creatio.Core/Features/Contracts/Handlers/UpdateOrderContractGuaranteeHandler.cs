using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Contracts.Handlers;

public class UpdateOrderContractGuaranteeHandler : IRequestHandler<UpdateOrderContractGuaranteeCommand>
{
    private readonly IDbContext _dbContext;

    public UpdateOrderContractGuaranteeHandler(
        IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(UpdateOrderContractGuaranteeCommand request, CancellationToken cancellationToken)
    {
        var contracts = await _dbContext.Contracts
            .Where(x => x.BtcOrderId == request.OrderId && x.StateId != DbConst.Contracts.States.Canceled)
            .ToListAsync(cancellationToken: cancellationToken);
        foreach (var contract in contracts)
        {
            contract.SetGuarantee(request.IsGuarantee);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
