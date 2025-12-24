using System.Text.Json.Serialization;

namespace Expertus.Creatio.Data.Integrations.Id3.Jobs;

public record Id3UpdateJobRequest
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("macroJobId")]
    public Guid? MacroJobId { get; set; }

    [JsonPropertyName("inactive")]
    public bool Inactive { get; set; }

    [JsonPropertyName("jobCode")]
    public string? JobCode { get; set; }
}
