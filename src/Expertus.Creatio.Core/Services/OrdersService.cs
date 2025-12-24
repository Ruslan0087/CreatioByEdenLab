using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Features.NumberGeneration.Commands;
using Expertus.Creatio.Data;
using MediatR;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Services;

public class OrdersService : IOrdersService
{
    private readonly IMediator _mediator;

    public OrdersService(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<int> GenerateNumberAsync()
    {
        return await _mediator.Send(new GenerateEntitySequenceNumberCommand(SysSettingsConst.OrderLastNumber));
    }
}
