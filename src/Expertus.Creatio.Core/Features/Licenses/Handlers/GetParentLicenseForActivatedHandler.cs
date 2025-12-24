using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Licenses.Queries;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Licenses.Handlers;

public class GetParentLicenseForActivatedHandler : IRequestHandler<GetParentLicenseForActivatedQuery, Guid>
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<GetParentLicenseForActivatedHandler> _logger;

    public GetParentLicenseForActivatedHandler(
        IDbContext dbContext,
        ILogger<GetParentLicenseForActivatedHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<Guid> Handle(GetParentLicenseForActivatedQuery request, CancellationToken cancellationToken)
    {
        _logger.LogWarning("Start GetParentLicenseForActivatedHandler licenseId: {@licenseId}", request.LicenseId);
        var activatedLicense = await FetchActivatedLicenseAsync(request.LicenseId, cancellationToken);
        if (activatedLicense is null)
        {
            _logger.LogWarning("ActivatedLicense is null");
            return default;
        }

        _logger.LogWarning("ActivatedLicense is not null, activatedLicense: {@activatedLicense}", activatedLicense.Id);
        var parentLicense = await FetchParentLicenseAsync(activatedLicense, cancellationToken);
        if (parentLicense is null)
        {
            _logger.LogWarning("ParentLicense is null");
            return default;
        }

        _logger.LogWarning("Finish GetParentLicenseForActivatedHandler. ParentLicense is not null, parentLicense: {@parentLicense}", parentLicense.Id);
        return parentLicense.Id;
    }

    private async Task<BtcLicenses?> FetchParentLicenseAsync(BtcLicenses activatedLicense, CancellationToken cancellationToken)
    {
        var licenses = await _dbContext.Licenses
            .Where(x => x.BtcLookup1Id == activatedLicense.BtcUcdContactId &&
                x.BtcUcdTypeId == DbConst.Licenses.Types.Classic &&
                x.BtcUKDStageId == DbConst.Licenses.Stages.Activated &&
                x.BtcUcdProduct!.BtcFormatProductId == activatedLicense.BtcUcdProduct!.BtcFormatProductId &&
                x.BtcUcdProduct!.BtcMainProduct2Id == activatedLicense.BtcUcdProduct!.BtcMainProduct2Id)
            .ToListAsync(cancellationToken);

        if (licenses.Count == 0)
        {
            return default;
        }

        _logger.LogWarning("FetchParentLicenseAsync, licenses > 0, licenses count: {@count}", licenses.Count);
        return licenses
            .FirstOrDefault(x => (x.BtcFinshDate <= activatedLicense.BtcUcdStartDate!.Value &&
                    x.BtcFinshDate.Value.AddMonths(2) >= activatedLicense.BtcUcdStartDate.Value) ||
                (x.BtcFinshDate >= activatedLicense.BtcUcdStartDate!.Value &&
                    CalculateWorkingDaysDifference(activatedLicense.BtcUcdStartDate!.Value, x.BtcFinshDate!.Value) <= 5));
    }

    private async Task<BtcLicenses?> FetchActivatedLicenseAsync(Guid requestLicenseId, CancellationToken cancellationToken)
    {
        return await _dbContext.Licenses
            .AsNoTracking()
            .Include(x => x.BtcUcdProduct)
            .Where(x => x.Id == requestLicenseId &&
                x.BtcUcdContactId != null &&
                x.BtcUcdProduct!.BtcFormatProductId != null &&
                x.BtcUcdProduct!.BtcMainProduct2Id != null &&
                x.BtcUcdStartDate != null)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private static int CalculateWorkingDaysDifference(DateTime startDate, DateTime endDate)
    {
        var workingDays = 0;
        for (var date = startDate; date <= endDate; date = date.AddDays(1))
        {
            if (IsWorkingDay(date))
            {
                workingDays++;
            }
        }

        return workingDays;
    }

    private static bool IsWorkingDay(DateTime date)
    {
        return date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday;
    }
}
