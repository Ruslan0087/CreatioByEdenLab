using AutoMapper;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Id3.Users.Models;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Id3.Users;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Id3.Users.GetUserByEmail;

public class GetId3UserByEmailHandler : IRequestHandler<GetId3UserByEmailQuery, Id3User>
{
    private readonly IDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetId3UserByEmailHandler(
        IDbContext dbContext,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<Id3User> Handle(GetId3UserByEmailQuery request, CancellationToken cancellationToken)
    {
        var contact = await _dbContext.Contacts
            .FirstOrDefaultAsync(x => x.Email == request.Email, cancellationToken);
        if (contact is null)
        {
            throw new EntityNotFoundException(nameof(Contact), Guid.Empty);
        }

        return _mapper.Map<Id3User>(contact);
    }
}
