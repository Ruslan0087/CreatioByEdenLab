using Edenlab.Creatio.Abstractions.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Id3.Users.UpdateCareer;

public class UpdateId3UserCareersHandler : IRequestHandler<UpdateId3UserCareersCommand>
{
    private readonly IDbContext _dbContext;
    private readonly IId3Service _id3Service;

    public UpdateId3UserCareersHandler(
        IDbContext dbContext,
        IId3Service id3Service)
    {
        _dbContext = dbContext;
        _id3Service = id3Service;
    }

    public async Task<Unit> Handle(UpdateId3UserCareersCommand request, CancellationToken cancellationToken)
    {
        var contact = await _dbContext.Contacts
            .Include(x => x.Job)
            .Include(x => x.Careers)
            .Where(x => x.BtcBitrixId == request.UserId)
            .FirstOrDefaultAsync(cancellationToken);
        if (contact is null)
        {
            throw new EntityNotFoundException(nameof(Contact), Guid.Empty);
        }

        var account = await FetchAccountAsync(request.Company, request.Edpou, cancellationToken);

        await using (await _id3Service.AcquireContactCareerLockAsync(contact.Id, cancellationToken))
        {
            var career = contact.Careers
                .OrderByDescending(x => x.CreatedOn)
                .FirstOrDefault(x => x.AccountId == account.Id);
            if (career is null)
            {
                contact.AddPrimaryCareer(account, contact.Job, request.Actual);
            }
            else
            {
                career.Actualize(contact.Job, request.Actual);
            }

            contact.ActualizeAccountCareers(account.Id);
            contact.UpdateAccount(account);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }

    private async Task<Account> FetchAccountAsync(string name, string edpou, CancellationToken ct)
    {
        var account = await _dbContext.Accounts
            .Where(x => x.BtcEDRPOU1 == edpou)
            .FirstOrDefaultAsync(ct);
        if (account is null)
        {
            account = Account.Create(name, edpou);
            _dbContext.Accounts.Add(account);
        }

        return account;
    }
}
