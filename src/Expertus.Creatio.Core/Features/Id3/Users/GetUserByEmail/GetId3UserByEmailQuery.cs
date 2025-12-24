using Expertus.Creatio.Core.Features.Id3.Users.Models;
using Expertus.Creatio.Data.Integrations.Id3.Users;
using MediatR;

namespace Expertus.Creatio.Core.Features.Id3.Users.GetUserByEmail;

public record GetId3UserByEmailQuery(string Email) : IRequest<Id3User>;
