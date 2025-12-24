using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Lots;

public class Id3GetActiveLotPagingMetaDataResponse
{
    [JsonPropertyName("page")]
    public int Page { get; set; }

    [JsonPropertyName("perPage")]
    public int PerPage { get; set; }

    [JsonPropertyName("nextPage")]
    public int? NextPage { get; set; }

    [JsonPropertyName("prevPage")]
    public int? PrevPage { get; set; }
}
