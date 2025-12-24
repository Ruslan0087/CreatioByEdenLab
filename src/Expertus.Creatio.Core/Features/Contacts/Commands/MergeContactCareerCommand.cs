using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Contacts.Commands;

public record MergeContactCareerCommand(Guid ContactId, Guid AccountId) : IRequest;
