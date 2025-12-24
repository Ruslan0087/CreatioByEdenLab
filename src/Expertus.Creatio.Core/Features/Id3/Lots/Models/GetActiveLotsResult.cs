using Expertus.Creatio.Data.Lots;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Id3.Lots.Models;

public record GetActiveLotsResult
{
    public IEnumerable<GetActiveLotsDataResult>? Data { get; set; }

    public GetActiveLotsPagingMetaDataResult Meta { get; set; } = null!;
}
