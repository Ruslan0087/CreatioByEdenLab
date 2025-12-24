using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IEmailCampaignsService
{
    void ScheduleCampaign(Guid campaignId, string campaignName, DateTime startDate);
    void CancelCampaign(Guid campaignId, string campaignName);
    Task StartCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default);
}
