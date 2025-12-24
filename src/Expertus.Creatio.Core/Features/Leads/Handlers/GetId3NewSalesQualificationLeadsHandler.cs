using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Leads.Queries;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Leads.Handlers;

public class GetId3NewSalesQualificationLeadsHandler
    : IRequestHandler<GetId3NewSalesQualificationLeadsQuery, IEnumerable<Lead>>
{
    private readonly IDbContext _dbContext;
    private readonly IDateTimeService _dateTimeService;

    public GetId3NewSalesQualificationLeadsHandler(
        IDbContext dbContext,
        IDateTimeService dateTimeService)
    {
        _dbContext = dbContext;
        _dateTimeService = dateTimeService;
    }

    public async Task<IEnumerable<Lead>> Handle(GetId3NewSalesQualificationLeadsQuery request, CancellationToken cancellationToken)
    {
        var createdOn = _dateTimeService.UtcNow.AddDays(-(request.DaysToProcess ?? 1));
        var contactIds = (await _dbContext.Contacts
            .AsNoTracking()
            .Where(y => y.Leads.Any(x => (y.Id == x.QualifiedContactId) &&
                                         (x.LeadTypeId == DbConst.Leads.Types.NewSales &&
                                          x.QualifyStatusId == DbConst.Leads.QualifyStatuses.Qualification &&
                                          request.MainProductTypeIds.ToList().Contains(x.BtcLeadMainProductTypeId) &&
                                          x.QualifiedContactId != null &&
                                          x.CreatedOn >= createdOn &&
                                          x.CreatedOn <= _dateTimeService.UtcNow)))
            .Skip(request.Skip ?? 0)
            .Take(request.Take ?? 1000)
            .OrderBy(x => x.Id)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken: cancellationToken)).Select(x => x as Guid?).ToList();
        var query = _dbContext.Leads
            .AsNoTracking()
            .Include(x => x.BtcProductVersion)
            .Where(x =>
                x.QualifiedContactId != null &&
                x.LeadTypeId == DbConst.Leads.Types.NewSales &&
                x.QualifyStatusId == DbConst.Leads.QualifyStatuses.Qualification &&
                request.MainProductTypeIds.ToList().Contains(x.BtcLeadMainProductTypeId) &&
                x.CreatedOn >= createdOn &&
                x.CreatedOn <= _dateTimeService.UtcNow);
        return contactIds.Count > 0
            ? await query.Where(x => contactIds.ToList().Contains(x.QualifiedContactId))
                .ToListAsync(cancellationToken: cancellationToken)
            : new List<Lead>();
    }
}
