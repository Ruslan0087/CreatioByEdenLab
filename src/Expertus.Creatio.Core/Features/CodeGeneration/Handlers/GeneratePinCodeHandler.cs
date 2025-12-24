using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Features.CodeGeneration.Commands;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.CodeGeneration.Handlers;

public class GeneratePinCodeHandler(
        IDbContext dbContext,
        IDistributedLock distributedLock,
        IUniqueCodeService uniqueCodeService)
    : IRequestHandler<GeneratePinCodeCommand, string>
{
    private const string LockKey = "PinCodes";

    public async Task<string> Handle(
        GeneratePinCodeCommand command,
        CancellationToken cancellationToken)
    {
        var code = uniqueCodeService.GeneratePinCode();
        while (!await IsAvailableAsync(code, cancellationToken))
        {
            code = uniqueCodeService.GeneratePinCode();
        }

        return code;
    }

    private async Task<bool> IsAvailableAsync(string code, CancellationToken cancellationToken)
    {
        await using (await distributedLock.AcquireLock(LockKey, cancellationToken: cancellationToken))
        {
            var existsInDb = await dbContext.PinCodes.AnyAsync(x => x.BtcPinCode == code, cancellationToken);
            if (existsInDb)
            {
                return false;
            }

            var entity = BtcPINCode.Create(code);
            dbContext.PinCodes.Add(entity);
            await dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
