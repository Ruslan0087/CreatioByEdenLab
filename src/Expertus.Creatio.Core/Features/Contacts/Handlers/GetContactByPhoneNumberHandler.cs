using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Contacts.Queries;
using Expertus.Creatio.Data;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Contacts.Handlers;

public sealed class GetContactByPhoneNumberHandler : IRequestHandler<GetContactByPhoneNumberQuery, Guid?>
{
    private readonly IDbContext _dbContext;

    public GetContactByPhoneNumberHandler(
        IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid?> Handle(
        GetContactByPhoneNumberQuery request,
        CancellationToken cancellationToken)
    {
        var searchNumber = ReversePhoneNumber(request.PhoneNumber);
        var contactId = await _dbContext.ContactCommunications
            .Where(x => x.SearchNumber == searchNumber &&
                x.ComTypeByCommunications.Any(y => y.CommunicationTypeId == x.CommunicationTypeId &&
                    y.CommunicationId == DbConst.Communication.Phone))
            .Select(x => x.ContactId)
            .FirstOrDefaultAsync(cancellationToken: cancellationToken);
        return contactId;
    }

    private static string ReversePhoneNumber(string phoneNumber)
    {
        var phoneDigits = RegularExpressions.OnlyDigits.Replace(phoneNumber, string.Empty);
        var phoneDigitsArray = phoneDigits.ToCharArray();
        Array.Reverse(phoneDigitsArray);
        return new string(phoneDigitsArray);
    }
}
