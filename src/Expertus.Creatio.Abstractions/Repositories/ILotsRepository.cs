using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface ILotsRepository
{
    Task<IEnumerable<BtcLot>> GetActiveLotsAsync(int skipRecordsCount, int takeRecordsCount);

    Task GrantLotReadRightsAsync(Guid lotId, IEnumerable<Guid> sysAdminUnitIds, CancellationToken cancellationToken = default);

    Task RevokeLotRightsAsync(Guid lotId, IEnumerable<Guid> skipSysAdminUnitIds, CancellationToken cancellationToken = default);
}
