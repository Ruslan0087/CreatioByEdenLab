using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Lots;

public class Id3GetActiveLotsResponse
{
    [JsonPropertyName("data")]
    public IEnumerable<Id3GetActiveLotsDataResponse>? Data { get; set; }

    [JsonPropertyName("meta")]
    public Id3GetActiveLotPagingMetaDataResponse? Meta { get; set; }
}
