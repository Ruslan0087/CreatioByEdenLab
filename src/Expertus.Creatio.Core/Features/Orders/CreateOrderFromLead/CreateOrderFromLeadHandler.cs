using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Orders.CreateOrderFromLead;

public class CreateOrderFromLeadHandler : IRequestHandler<CreateOrderFromLeadCommand, Guid>
{
    private readonly IDbContext _dbContext;

    public CreateOrderFromLeadHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(CreateOrderFromLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await _dbContext.Leads
            .Include(x => x.QualifiedContact)
            .Where(x => x.Id == request.LeadId)
            .FirstOrDefaultAsync(cancellationToken);
        if (lead is null)
        {
            throw new EntityNotFoundException(nameof(Lead), request.LeadId);
        }

        if (lead.QualifiedContact is not null)
        {
            var contactCommunications = await _dbContext.ContactCommunications
                .Where(x => x.ContactId == lead.QualifiedContact.Id)
                .ToListAsync(cancellationToken);
            lead.QualifiedContact.Communications = contactCommunications;
        }

        var order = lead.CreateOrder();
        _dbContext.Orders.Add(order);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return order.Id;
    }
}
