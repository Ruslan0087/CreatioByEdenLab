using MediatR;

namespace Expertus.Creatio.Core.Features.Id3.Users.Commands;

public record UpdateId3EmailCommand(string UserId) : IRequest
{
    public string Email { get; set; } = default!;
    public string EmailNew { get; set; } = default!;
    public string EmailChangeLink { get; set; } = default!;
}
