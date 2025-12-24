using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Core.Features.Lots.Commands;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Threading.Tasks;
using Expertus.Creatio.Abstractions.Persistence;
using System.Linq;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;

namespace Expertus.Creatio.Core.Interceptors;

public class LotsInterceptor : BaseEntityInterceptor<BtcLot>
{
    private readonly IMediator _mediator;
    private readonly IDbContext _dbContext;
    private readonly IDateTimeService _dateTimeService;
    private readonly ISysSettingsService _sysSettingsService;

    public LotsInterceptor(
        IMediator mediator,
        IDbContext dbContext,
        IDateTimeService dateTimeService,
        ISysSettingsService sysSettingsService)
    {
        _mediator = mediator;
        _dbContext = dbContext;
        _dateTimeService = dateTimeService;
        _sysSettingsService = sysSettingsService;
    }

    public override async ValueTask BeforeInsertAsync(BtcLot entity)
    {
        await GenerateCodeAsync(entity);
        await SetBtcPriceListAsync(entity);
        entity.ResetAdditionalMultiAccessAmount();
    }

    private async Task GenerateCodeAsync(BtcLot entity)
    {
        if (entity.OnlineStoreCode != default)
        {
            return;
        }

        var code = await _mediator.Send(new GenerateLotOnlineStoreCodeCommand());
        entity.SetOnlineStoreCode(code);
    }

    private async Task SetBtcPriceListAsync(BtcLot entity)
    {
        if (string.IsNullOrWhiteSpace(entity.BtcPriceList))
        {
            var dateNow = _dateTimeService.UtcNow;
            var lastLotDate = await _dbContext.Lots
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedOn)
                .FirstOrDefaultAsync();
            if (lastLotDate?.CreatedOn is not null && lastLotDate.CreatedOn.Value.Year < dateNow.Year)
            {
                _sysSettingsService.SetValue(SysSettingsConst.BtcLotNumberInCurrentYear, 0);
            }

            var currentNumber = _sysSettingsService.GetValue<int>(SysSettingsConst.BtcLotNumberInCurrentYear);
            entity.SetBtcPriceList(dateNow, currentNumber);
            _sysSettingsService.SetValue(SysSettingsConst.BtcLotNumberInCurrentYear, currentNumber + 1);
        }
    }
}
