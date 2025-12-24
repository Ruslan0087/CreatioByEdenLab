using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface ICampaignsRepository
{
    Task<IEnumerable<Guid>> GetCampaignManagerIdsByPrescriptIdAsync(Guid prescriptId, CancellationToken cancellationToken = default);
}
