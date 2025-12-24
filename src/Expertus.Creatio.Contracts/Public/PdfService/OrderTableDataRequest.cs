using System.Collections.Generic;

namespace Expertus.Creatio.Contracts.Public.PdfService;

public class OrderTableDataRequest
{
    public string EntityName { get; set; } = default!;
    public string ReportTableCaption { get; set; } = default!;
    public IEnumerable<Dictionary<string, object>> Rows { get; set; } = default!;
}
