using Expertus.Creatio.Core.Features.EmailCampaigns.Dto;
using MediatR;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.EmailCampaigns.Commands;

public record UnsubscribeContactDirectionCommand(IEnumerable<UnsubscribeContactDirectionItem> Items) : IRequest;
