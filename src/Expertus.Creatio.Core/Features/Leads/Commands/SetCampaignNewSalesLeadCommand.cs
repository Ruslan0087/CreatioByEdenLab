using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Leads.Commands;

public record SetCampaignNewSalesLeadCommand(Guid LeadId) : IRequest;
