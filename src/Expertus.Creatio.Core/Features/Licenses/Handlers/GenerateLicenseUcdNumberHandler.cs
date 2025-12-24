using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Features.Licenses.Commands;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Licenses.Handlers;

public class GenerateLicenseUcdNumberHandler(
    IDbContext dbContext,
    IDistributedLock distributedLock,
    IUniqueCodeService uniqueCodeService) : IRequestHandler<GenerateLicenseUcdNumberCommand, string>
{
    private const string LockKey = "LicenseCodes";

    public async Task<string> Handle(
        GenerateLicenseUcdNumberCommand command,
        CancellationToken cancellationToken)
    {
        var code = uniqueCodeService.GenerateLicenseCode();
        while (!await IsAvailableAsync(code, cancellationToken))
        {
            code = uniqueCodeService.GenerateLicenseCode();
        }

        return code;
    }

    private async Task<bool> IsAvailableAsync(string code, CancellationToken cancellationToken)
    {
        await using (await distributedLock.AcquireLock(LockKey, cancellationToken: cancellationToken))
        {
            var existsInDb = await dbContext.BtcLicenseCodes.AnyAsync(x => x.BtcCode == code, cancellationToken);
            var isAvailable = !existsInDb;
            if (!isAvailable)
            {
                return false;
            }

            dbContext.BtcLicenseCodes.Add(new BtcLicensesCode
            {
                BtcCode = code
            });
            await dbContext.SaveChangesAsync(cancellationToken);

            return isAvailable;
        }
    }
}
