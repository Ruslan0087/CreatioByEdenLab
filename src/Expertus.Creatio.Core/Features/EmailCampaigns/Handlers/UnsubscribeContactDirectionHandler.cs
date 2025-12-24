using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.EmailCampaigns.Commands;
using Expertus.Creatio.Data;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.EmailCampaigns.Handlers;

public class UnsubscribeContactDirectionHandler : IRequestHandler<UnsubscribeContactDirectionCommand>
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<UnsubscribeContactDirectionHandler> _logger;
    private readonly ISysSettingsService _sysSettingsService;

    public UnsubscribeContactDirectionHandler(
        IDbContext dbContext,
        ILogger<UnsubscribeContactDirectionHandler> logger,
        ISysSettingsService sysSettingsService)
    {
        _dbContext = dbContext;
        _logger = logger;
        _sysSettingsService = sysSettingsService;
    }

    public async Task<Unit> Handle(UnsubscribeContactDirectionCommand request, CancellationToken cancellationToken)
    {
        var logEnabled = _sysSettingsService.GetValue<bool>(SysSettingsConst.EsputnikWebhooksLogging);
        if (logEnabled)
        {
            _logger.LogInformation("Unsubscribe contact directions command started. Items count: {@Count}", request.Items.Count());
        }

        try
        {
            foreach (var item in request.Items)
            {
                if (item.ContactId is null || item.EmailCampaignAudienceId is null)
                {
                    if (logEnabled)
                    {
                        _logger.LogWarning("Unsubscribe contact directions was skipped for {@Item} item", item);
                    }

                    continue;
                }

                var esputnikAccountId = await _dbContext.EmailCampaignAudiences
                    .Where(x => x.Id == item.EmailCampaignAudienceId)
                    .Select(x => x.EmailCampaign!.EsputnikAccountId)
                    .FirstOrDefaultAsync(cancellationToken);
                if (esputnikAccountId is null)
                {
                    throw new BusinessException("eSputnik account id is not specified");
                }

                var contactDirections = await _dbContext.ContactDirections
                    .Where(x => x.ContactId == item.ContactId &&
                        x.IsSubscribedToEmailNewsletter &&
                        x.EsputnikAccountDirections.Any(y =>
                            y.DirectionId == x.DirectionId &&
                            y.EsputnikAccountId == esputnikAccountId))
                    .ToListAsync(cancellationToken: cancellationToken);
                foreach (var contactDirection in contactDirections)
                {
                    contactDirection.IsSubscribedToEmailNewsletter = false;
                    contactDirection.SubscriptionStatusSourceId = DbConst.SubscriptionStatusSources.Esputnik;
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unsubscribe contact directions failed");
        }

        if (logEnabled)
        {
            _logger.LogInformation("Unsubscribe contact directions command completed");
        }

        return Unit.Value;
    }
}
