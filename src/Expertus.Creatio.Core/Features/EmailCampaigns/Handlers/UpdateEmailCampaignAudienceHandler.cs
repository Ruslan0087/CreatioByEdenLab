using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.EmailCampaigns.Commands;
using Expertus.Creatio.Data;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.EmailCampaigns.Handlers;

public class UpdateEmailCampaignAudienceHandler : IRequestHandler<UpdateEmailCampaignAudienceCommand>
{
    private readonly IEmailCampaignAudienceRepository _audienceRepository;
    private readonly ILogger<UpdateEmailCampaignAudienceHandler> _logger;
    private readonly ISysSettingsService _sysSettingsService;

    public UpdateEmailCampaignAudienceHandler(
        IEmailCampaignAudienceRepository audienceRepository,
        ILogger<UpdateEmailCampaignAudienceHandler> logger,
        ISysSettingsService sysSettingsService)
    {
        _audienceRepository = audienceRepository;
        _logger = logger;
        _sysSettingsService = sysSettingsService;
    }

    public async Task<Unit> Handle(UpdateEmailCampaignAudienceCommand request, CancellationToken cancellationToken)
    {
        var logEnabled = _sysSettingsService.GetValue<bool>(SysSettingsConst.EsputnikWebhooksLogging);
        if (logEnabled)
        {
            _logger.LogInformation("Updating email campaign audience entities command started. Items count: {@Count}", request.Items.Count());
        }

        foreach (var item in request.Items.GroupBy(x => x.Id).Select(x => x.Last()))
        {
            if (item.Id is null)
            {
                if (logEnabled)
                {
                    _logger.LogWarning("Updating email campaign audience entity was skipped with for {@Item} item", item);
                }

                continue;
            }

            try
            {
                await _audienceRepository.UpdateStatusAsync(item.Id.Value, item.Status, item.UpdateDateTime);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Updating email campaign audience entity failed with {@Item} item", item);
            }
        }

        if (logEnabled)
        {
            _logger.LogInformation("Email campaign audience entities command completed.");
        }

        return Unit.Value;
    }
}
