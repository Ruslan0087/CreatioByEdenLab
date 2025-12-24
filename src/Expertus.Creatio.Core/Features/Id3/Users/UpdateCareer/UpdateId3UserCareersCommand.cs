using MediatR;

namespace Expertus.Creatio.Core.Features.Id3.Users.UpdateCareer;

public record UpdateId3UserCareersCommand(string UserId) : IRequest
{
    public string Edpou { get; set; } = default!;
    public string Company { get; set; } = default!;
    public bool Actual { get; set; }
}
