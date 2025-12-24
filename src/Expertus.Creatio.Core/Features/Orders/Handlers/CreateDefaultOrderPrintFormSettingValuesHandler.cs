using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Orders.Handlers;

public class CreateDefaultOrderPrintFormSettingValuesHandler : IRequestHandler<CreateDefaultOrderPrintFormSettingValuesCommand>
{
    private readonly IDbContext _dbContext;
    private readonly IPrintFormSettingsRepository _printFormSettingsRepository;

    public CreateDefaultOrderPrintFormSettingValuesHandler(
        IDbContext dbContext,
        IPrintFormSettingsRepository printFormSettingsRepository)
    {
        _dbContext = dbContext;
        _printFormSettingsRepository = printFormSettingsRepository;
    }

    public async Task<Unit> Handle(CreateDefaultOrderPrintFormSettingValuesCommand request, CancellationToken cancellationToken)
    {
        var rules = await _printFormSettingsRepository.GetDefaultOrderRulesAsync(request.OrderId, request.PrintFormId);
        foreach (var rule in rules)
        {
            var settingValue = OrderPrintFormSettingValue.CreateDefaultValue(request.OrderId, request.PrintFormId, rule);
            _dbContext.OrderPrintFormSettingValues.Add(settingValue);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
