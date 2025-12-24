using System;

namespace Expertus.Creatio.Core.Features.EmailCampaigns.Dto;

public record EmailCampaignAudienceItem
{
    public Guid? Id { get; set; }

    public string? Status { get; set; }

    public DateTime? UpdateDateTime { get; set; }
}
