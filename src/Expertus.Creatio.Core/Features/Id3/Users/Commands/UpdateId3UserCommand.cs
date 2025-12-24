using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Id3.Users.Commands;

public record UpdateId3UserCommand(string UserId) : IRequest
{
    public string? Surname { get; set; }
    public string? GivenName { get; set; }
    public string? MiddleName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? MobilePhone { get; set; }
    public string? MobilePhoneVerified { get; set; }
    public string? Company { get; set; }
    public string? JobTitle { get; set; }
    public string? JobCode { get; set; }
}
