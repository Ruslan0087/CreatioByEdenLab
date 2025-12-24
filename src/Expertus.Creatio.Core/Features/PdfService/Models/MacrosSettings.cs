using Newtonsoft.Json;

namespace Expertus.Creatio.Core.Features.PdfService.Models;

public class MacrosSettings
{
    [JsonProperty(PropertyName = "caption")]
    public string Caption { get; set; } = default!;

    [JsonProperty(PropertyName = "path")]
    public string Path { get; set; } = default!;

    [JsonProperty(PropertyName = "metaPath")]
    public string MetaPath { get; set; } = default!;

    [JsonProperty(PropertyName = "metaPathCaption")]
    public string MetaPathCaption { get; set; } = default!;

    [JsonProperty(PropertyName = "aggregationType")]
    public string AggregationType { get; set; } = default!;

    [JsonProperty(PropertyName = "subFilters")]
    public string? SubFilters { get; set; }

    [JsonProperty(PropertyName = "dataValueType")]
    public string DataValueType { get; set; } = default!;
}
