using AutoMapper;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Id3.Users.Models;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Id3.Users.CreateUser;

public class CreateId3UserHandler : IRequestHandler<CreateId3UserCommand, Id3User>
{
    private readonly IDbContext _dbContext;
    private readonly IMapper _mapper;

    public CreateId3UserHandler(
        IDbContext dbContext,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<Id3User> Handle(CreateId3UserCommand request, CancellationToken cancellationToken)
    {
        var id3User = _mapper.Map<Id3User>(request);

        var account = string.IsNullOrEmpty(request.Company) ?
            null :
            await _dbContext.Accounts
                .FirstOrDefaultAsync(x => x.Name == request.Company, cancellationToken) ??
                new Account { Name = request.Company! };
        var job = string.IsNullOrEmpty(request.JobCode) ?
            null :
            await _dbContext.Jobs.FirstOrDefaultAsync(x => x.BtcJobId3 == request.JobCode, cancellationToken);

        var contact = id3User.CreateContact(account, job);
        _dbContext.Contacts.Add(contact);

        await _dbContext.SaveChangesAsync(cancellationToken);

        id3User.UserId = contact.BtcBitrixId;
        id3User.UpdateDate = contact.ModifiedOn!.Value.ToString("o");

        return id3User;
    }
}
