using Expertus.Creatio.Data.Integrations.Id3;
using MediatR;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Id3.Users.UpdateDirections;

public record UpdateId3UserDirectionsCommand(string UserId, ICollection<UserDirection> UserDirections) : IRequest;
