using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Features.Id3.Users.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Id3.Users.Handlers;

public class UpdateId3UserHandler : IRequestHandler<UpdateId3UserCommand>
{
    private readonly IDbContext _dbContext;
    private readonly IId3Service _id3Service;

    public UpdateId3UserHandler(
        IDbContext dbContext,
        IId3Service id3Service)
    {
        _dbContext = dbContext;
        _id3Service = id3Service;
    }

    public async Task<Unit> Handle(UpdateId3UserCommand request, CancellationToken cancellationToken)
    {
        var contact = await _dbContext.Contacts.FirstOrDefaultAsync(x => x.BtcBitrixId == request.UserId, cancellationToken);
        if (contact is null)
        {
            throw new EntityNotFoundException(nameof(Contact), Guid.Empty);
        }

        if (contact.TypeId == DbConst.Contacts.Types.Employee)
        {
            return Unit.Value;
        }

        var job = await GetJobAsync(request.JobCode);
        contact.Surname = request.Surname ?? string.Empty;
        contact.GivenName = request.GivenName ?? string.Empty;
        contact.MiddleName = request.MiddleName ?? string.Empty;
        contact.BirthDate = request.BirthDate;
        contact.BtcJobId3 = request.JobCode;
        contact.JobId = job?.Id;
        if (string.IsNullOrEmpty(contact.JobTitle))
        {
            contact.JobTitle = job?.Name;
        }

        contact.AccountId = await GetOrCreateAccountAsync(request.Company, contact.AccountId, cancellationToken);
        await MergeMobilePhonesAsync(
            contact,
            request.MobilePhone ?? string.Empty,
            request.MobilePhoneVerified ?? string.Empty,
            cancellationToken);

        await using var locker = await _id3Service.AcquireUserLockAsync(contact.Id, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }

    private async Task<Guid?> GetOrCreateAccountAsync(string? company, Guid? currentAccountId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(company))
        {
            return currentAccountId;
        }

        var account = await _dbContext.Accounts
            .Select(x => new { x.Id, x.Name })
            .FirstOrDefaultAsync(x => x.Name == company, cancellationToken);
        return account?.Id ?? currentAccountId;
    }

    private async Task MergeMobilePhonesAsync(
        Contact contact,
        string mobilePhone,
        string mobilePhoneVerified,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(mobilePhone) && string.IsNullOrEmpty(mobilePhoneVerified))
        {
            return;
        }

        if (!string.IsNullOrEmpty(mobilePhone) && string.IsNullOrEmpty(mobilePhoneVerified))
        {
            contact.MobilePhone = mobilePhone;
            return;
        }

        contact.EdlIsMobilePhoneVerified = true;
        await MergeMobilePhoneCommunicationAsync(
            contact.Id,
            mobilePhone,
            mobilePhoneVerified,
            cancellationToken);
    }

    private async Task MergeMobilePhoneCommunicationAsync(
        Guid contactId,
        string mobilePhone,
        string mobilePhoneVerified,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(mobilePhoneVerified))
        {
            return;
        }

        var communications = await _dbContext.ContactCommunications
            .Where(x => x.ContactId == contactId &&
                x.CommunicationTypeId == DbConst.Communication.Types.MobilePhone)
            .ToListAsync(cancellationToken);

        foreach (var mobilePhoneCommunication in communications.Where(x => x.Number != mobilePhoneVerified))
        {
            mobilePhoneCommunication.Primary = false;
        }

        var verifiedCommunication = communications.FirstOrDefault(x => x.Number == mobilePhoneVerified);
        if (verifiedCommunication is null)
        {
            _dbContext.ContactCommunications.Add(
                ContactCommunication.CreateMobilePhone(contactId, mobilePhoneVerified, true));
        }
        else
        {
            verifiedCommunication.Primary = true;
        }

        if (string.IsNullOrEmpty(mobilePhone) || communications.Any(x => x.Number == mobilePhone))
        {
            return;
        }

        _dbContext.ContactCommunications.Add(ContactCommunication.CreateMobilePhone(contactId, mobilePhone));
    }

    private async Task<Job?> GetJobAsync(string? jobCode)
    {
        var job = await _dbContext.Jobs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BtcJobId3 == jobCode);
        return job;
    }
}
