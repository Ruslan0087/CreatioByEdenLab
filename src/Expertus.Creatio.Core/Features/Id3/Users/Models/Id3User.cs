using Expertus.Creatio.Data.Entities;
using System;

namespace Expertus.Creatio.Core.Features.Id3.Users.Models;

public class Id3User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? UserId { get; set; }
    public string? UpdateDate { get; set; }
    public string? Email { get; set; }
    public string? LastName { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? MobilePhone { get; set; }

    public Contact CreateContact(Account? account, Job? job)
    {
        return new Contact
        {
            Id = Id,
            Email = Email!,
            BtcEmailVerification = Email!,
            Surname = LastName,
            GivenName = FirstName!,
            MiddleName = MiddleName,
            BirthDate = BirthDate,
            MobilePhone = MobilePhone,
            Account = account,
            Job = job,
            JobTitle = job?.ToString(),
            BtcJobId3 = job?.BtcJobId3,
            BtcCreatedInID3 = true
        };
    }
}
