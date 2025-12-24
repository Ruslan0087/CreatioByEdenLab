using Newtonsoft.Json;
using System;

namespace Expertus.Creatio.Core.Features.PdfService.Models;

public class EntityColumnInfo
{
    [JsonProperty(PropertyName = "path")]
    public string? Path { get; set; }

    [JsonIgnore]
    public string ColumnName { get; set; } = default!;

    [JsonIgnore]
    public Guid ReportTableId { get; set; }
}
