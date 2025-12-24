using System.Text.Json.Serialization;

namespace Expertus.Creatio.Contracts.Public.Id3.Lots;

public class Id3GetActiveLotsCountResponse : Id3Response
{
    [JsonPropertyName("count")]
    public int Count { get; set; }
}
