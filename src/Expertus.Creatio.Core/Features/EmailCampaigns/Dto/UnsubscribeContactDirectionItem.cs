using System;

namespace Expertus.Creatio.Core.Features.EmailCampaigns.Dto;

public record UnsubscribeContactDirectionItem
{
    public Guid? ContactId { get; set; }

    public Guid? EmailCampaignAudienceId { get; set; }
}
