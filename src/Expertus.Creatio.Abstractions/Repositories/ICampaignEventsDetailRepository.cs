using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface ICampaignEventsDetailRepository
{
    Task<IEnumerable<BtcCampaniaEventsDetail>> GetByEventIdAsync(Guid eventId);
}
