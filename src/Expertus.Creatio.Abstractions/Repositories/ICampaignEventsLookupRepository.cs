using Expertus.Creatio.Data.Campaigns;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface ICampaignEventsLookupRepository
{
    Task<CampaignEventDto?> GetByIdAsync(Guid id);
}
