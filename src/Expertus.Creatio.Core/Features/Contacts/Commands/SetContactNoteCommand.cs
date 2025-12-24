using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Contacts.Commands;

public record SetContactNoteCommand(Guid ContactId, string? ContactNote) : IRequest;
