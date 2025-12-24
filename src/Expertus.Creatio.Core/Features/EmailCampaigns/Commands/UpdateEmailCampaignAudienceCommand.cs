using Expertus.Creatio.Core.Features.EmailCampaigns.Dto;
using MediatR;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.EmailCampaigns.Commands;

public record UpdateEmailCampaignAudienceCommand(IEnumerable<EmailCampaignAudienceItem> Items) : IRequest;
