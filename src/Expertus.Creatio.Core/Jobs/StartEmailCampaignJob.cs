using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using Quartz;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Jobs;

public class StartEmailCampaignJob : IJob
{
    private readonly ILogger<StartEmailCampaignJob> _logger;
    private readonly IEmailCampaignsService _emailCampaignsService;

    public StartEmailCampaignJob(
        ILogger<StartEmailCampaignJob> logger,
        IEmailCampaignsService emailCampaignsService)
    {
        _logger = logger;
        _emailCampaignsService = emailCampaignsService;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        if (!context.JobDetail.JobDataMap.TryGetValue("CampaignId", out var campaignId))
        {
            _logger.LogWarning("Unable to find CampaignId parameter to start a campaign for Job {@Job}", context.JobDetail.Key);
            return;
        }

        _logger.LogInformation("Email campaign {@CampaignId} started processing", campaignId);

        try
        {
            await _emailCampaignsService.StartCampaignAsync(new Guid(campaignId.ToString()), context.CancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email campaign {@CampaignId} job failed", campaignId);
        }

        _logger.LogInformation("Email campaign {@CampaignId} finished processing", campaignId);
    }
}
