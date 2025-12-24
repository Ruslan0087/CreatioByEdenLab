using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Orders.AddSelectedLotsToOrder;

public class AddSelectedLotsToOrderHandler : IRequestHandler<AddSelectedLotsToOrderCommand>
{
    private readonly IDbContext _dbContext;
    private readonly ISysSettingsService _sysSettingsService;

    public AddSelectedLotsToOrderHandler(
        IDbContext dbContext,
        ISysSettingsService sysSettingsService)
    {
        _dbContext = dbContext;
        _sysSettingsService = sysSettingsService;
    }

    public async Task<Unit> Handle(AddSelectedLotsToOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _dbContext.Orders
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.Id == request.OrderId, cancellationToken);
        if (order is null)
        {
            throw new EntityNotFoundException(nameof(Order), request.OrderId);
        }

        var lots = await _dbContext.Lots
            .Include(x => x.MainDials.Where(y => y.BtcNomenclatureId != null))
                .ThenInclude(x => x.BtcLotVNabore)
            .Where(x => request.Lots.Contains(x.Id))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        foreach (var lotProduct in lots.SelectMany(x => x.MainDials))
        {
            var nomenclature = await _dbContext.Products
                .Include(x => x.BtcLeadProduct).ThenInclude(y => y!.BtcMainProduct2)
                .FirstOrDefaultAsync(x => x.Id == lotProduct.BtcNomenclatureId, cancellationToken);
            lotProduct.BtcNomenclature = nomenclature;
            order.AddProductLineFromLot(lotProduct, _sysSettingsService);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
