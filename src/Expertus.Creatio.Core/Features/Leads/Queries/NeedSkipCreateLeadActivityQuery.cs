using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Leads.Queries;

public record NeedSkipCreateLeadActivityQuery(Guid LeadId) : IRequest<bool>;
