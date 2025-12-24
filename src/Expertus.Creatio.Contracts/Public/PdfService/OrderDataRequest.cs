using System.Collections.Generic;

namespace Expertus.Creatio.Contracts.Public.PdfService;

public class OrderDataRequest
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public Dictionary<string, object> Columns { get; set; } = default!;
    public IEnumerable<OrderTableDataRequest> Tables { get; set; } = default!;
}
