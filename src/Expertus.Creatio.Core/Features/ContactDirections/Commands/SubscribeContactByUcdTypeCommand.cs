using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.ContactDirections.Commands;

public record SubscribeContactByUcdTypeCommand(Guid ContactId, Guid UcdTypeId, Guid UcdProductId) : IRequest;
