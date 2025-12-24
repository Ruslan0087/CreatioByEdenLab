using Expertus.Creatio.Core.Features.Id3.Users.Models;
using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Id3.Users.CreateUser;

public record CreateId3UserCommand : IRequest<Id3User>
{
    public string Email { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string GivenName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? MobilePhone { get; set; }
    public string? Company { get; set; }
    public string? JobCode { get; set; }
}
