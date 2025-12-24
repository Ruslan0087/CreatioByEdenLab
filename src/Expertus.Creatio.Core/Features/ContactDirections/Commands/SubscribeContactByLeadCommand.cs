using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.ContactDirections.Commands;

public record SubscribeContactByLeadCommand(Guid ContactId, Guid LeadProductId) : IRequest;
