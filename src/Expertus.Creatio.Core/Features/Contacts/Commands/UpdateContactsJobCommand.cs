using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Contacts.Commands;

public record UpdateContactsJobCommand(Guid CurrentPositionId, Guid NewPositionId) : IRequest;
