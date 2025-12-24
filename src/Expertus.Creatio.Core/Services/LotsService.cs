using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Services;

public class LotsService : ILotsService
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<LotsService> _logger;
    private readonly ILotsRepository _lotsRepository;
    private readonly ICampaignsRepository _campaignsRepository;

    public LotsService(
        IDbContext dbContext,
        ILogger<LotsService> logger,
        ILotsRepository lotsRepository,
        ICampaignsRepository campaignsRepository)
    {
        _dbContext = dbContext;
        _logger = logger;
        _lotsRepository = lotsRepository;
        _campaignsRepository = campaignsRepository;
    }

    public async Task GrantLotsRightsAsync(DateTime startDate, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting the granting of lot rights for the start date: {@StartDate}", startDate.Date);

        var lots = await _dbContext.Lots
            .Where(x => x.BtcLotTerm1 == startDate.Date && x.BtcLotNakazId != null)
            .ToListAsync(cancellationToken: cancellationToken);

        _logger.LogInformation("Found {@LotCount} lots to process.", lots.Count);

        var currentLotNumber = 0;

        try
        {
            foreach (var lot in lots)
            {
                var roles = (await _campaignsRepository.GetCampaignManagerIdsByPrescriptIdAsync(lot.BtcLotNakazId!.Value, cancellationToken))
                    .ToList();

                if (roles.Count > 0)
                {
                    await _lotsRepository.GrantLotReadRightsAsync(lot.Id, roles, cancellationToken);
                }

                currentLotNumber++;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to grant lot rights for the start date: {@StartDate}. Processed {@CurrentNumber} out of {@TotalNumber} lots.",
                startDate.Date,
                currentLotNumber,
                lots.Count);
            throw;
        }

        _logger.LogInformation("Successfully granted rights for all applicable lots.");
        _logger.LogInformation("Granting of lot rights for the start date: {@StartDate} has been completed.", startDate.Date);
    }


    public async Task RevokeLotsRightsAsync(DateTime endDate, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting the revocation of lot rights for the end date: {@EndDate}", endDate.Date);

        var lots = await _dbContext.Lots
            .Where(x => x.BtcLotTerm2 == endDate.Date)
            .ToListAsync(cancellationToken: cancellationToken);

        _logger.LogInformation("Found {@LotCount} lots to process.", lots.Count);
        var currentLotNumber = 0;

        try
        {
            foreach (var lot in lots)
            {
                var skipSysAdminUnits = new[]
                {
                    DbConst.SysAdminUnit.SystemAdministrators,
                    DbConst.SysAdminUnit.Supervisor,
                    DbConst.SysAdminUnit.Analyst,
                    DbConst.SysAdminUnit.BillingManager
                };
                await _lotsRepository.RevokeLotRightsAsync(lot.Id, skipSysAdminUnits, cancellationToken);
                currentLotNumber++;
                lot.Archive();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to revoke lot rights for the end date: {@EndDate}. Processed {@CurrentNumber} out of {@TotalNumber} lots.",
                endDate.Date,
                currentLotNumber,
                lots.Count);
            throw;
        }

        _logger.LogInformation("Lot rights have been successfully revoked.");

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("All lots have been successfully archived.");
        _logger.LogInformation("Revocation of lot rights for the end date: {@EndDate} has been completed.", endDate.Date);
    }
}
