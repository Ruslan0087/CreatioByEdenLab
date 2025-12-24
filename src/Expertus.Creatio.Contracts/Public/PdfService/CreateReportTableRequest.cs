using System.Collections.Generic;

namespace Expertus.Creatio.Contracts.Public.PdfService;

public class CreateReportTableRequest
{
    public string? Entity { get; set; }
    public string? Caption { get; set; }
    public IEnumerable<CreateReportEntityColumnRequest> Columns { get; set; } = new List<CreateReportEntityColumnRequest>();
}
