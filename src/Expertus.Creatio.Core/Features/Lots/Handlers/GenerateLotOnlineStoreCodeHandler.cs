using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Features.Lots.Commands;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Lots.Handlers;

public class GenerateLotOnlineStoreCodeHandler : IRequestHandler<GenerateLotOnlineStoreCodeCommand, int>
{
    private readonly ISysSettingsService _sysSettingsService;
    private readonly IDistributedLock _distributedLock;
    private const string LastNumberSysSettingName = "LotOnlineStoreCodeLastNumber";
    private const string LockKey = "LotOnlineStoreCodeGeneration";

    public GenerateLotOnlineStoreCodeHandler(
        ISysSettingsService sysSettingsService,
        IDistributedLock distributedLock)
    {
        _sysSettingsService = sysSettingsService;
        _distributedLock = distributedLock;
    }

    public async Task<int> Handle(GenerateLotOnlineStoreCodeCommand request, CancellationToken cancellationToken)
    {
        await using (await _distributedLock.AcquireLock(LockKey, cancellationToken: cancellationToken))
        {
            var lastNumber = _sysSettingsService.GetValue<int>(LastNumberSysSettingName);
            _sysSettingsService.SetValue(LastNumberSysSettingName, lastNumber + 1);
            return lastNumber;
        }
    }
}
