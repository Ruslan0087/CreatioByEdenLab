using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Leads.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Leads.Handlers;

public class SetCampaignNewSalesLeadHandler : IRequestHandler<SetCampaignNewSalesLeadCommand>
{
    private readonly IDbContext _dbContext;
    private readonly ICampaignEventsDetailRepository _campaignEventsDetailRepository;
    private readonly ICampaignProductsRepository _campaignProductsRepository;

    public SetCampaignNewSalesLeadHandler(
        IDbContext dbContext,
        ICampaignEventsDetailRepository campaignEventsDetailRepository,
        ICampaignProductsRepository campaignProductsRepository)
    {
        _dbContext = dbContext;
        _campaignEventsDetailRepository = campaignEventsDetailRepository;
        _campaignProductsRepository = campaignProductsRepository;
    }

    public async Task<Unit> Handle(SetCampaignNewSalesLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await _dbContext.Leads.FirstOrDefaultAsync(x => x.Id == request.LeadId, cancellationToken);
        if (lead is null)
        {
            throw new EntityNotFoundException(nameof(Lead), request.LeadId);
        }

        var campaignEvents = (await _campaignEventsDetailRepository.GetByEventIdAsync(lead.BtcMarketingEventId ?? Guid.Empty)).ToList();
        if (campaignEvents.Count > 0)
        {
            var campaignProducts = await _campaignProductsRepository.GetByProductIdAsync(
                lead.BtcLeadMainProductId ?? Guid.Empty);

            var campaignProduct = campaignProducts.FirstOrDefault(x =>
                campaignEvents.Exists(y => y.BtcBtcMcferCampaignId == x.BtcBtcMcferCampaignId));
            if (campaignProduct is not null)
            {
                lead.BtcLeadCampaignId = campaignProduct.BtcBtcMcferCampaignId;
            }
            else
            {
                lead.Disqualify(DbConst.Leads.DisqualifyReasons.NoMatchMainProduct);
            }
        }
        else
        {
            lead.Disqualify(DbConst.Leads.DisqualifyReasons.NoCampaignConnection);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
