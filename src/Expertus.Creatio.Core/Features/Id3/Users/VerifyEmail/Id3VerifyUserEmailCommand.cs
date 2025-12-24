using MediatR;

namespace Expertus.Creatio.Core.Features.Id3.Users.VerifyEmail;

public record Id3VerifyUserEmailCommand(string UserId) : IRequest;
