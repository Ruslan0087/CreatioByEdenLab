using System.Collections.Generic;
using System.Linq;

namespace Expertus.Creatio.Contracts.Public.PdfService;

public class CreateReportRequest
{
    public Guid Id { get; set; }
    public string? Caption { get; set; }
    public string? Entity { get; set; }
    public IEnumerable<CreateReportEntityColumnRequest> Columns { get; set; } = Enumerable.Empty<CreateReportEntityColumnRequest>();
    public IEnumerable<CreateReportTableRequest> Tables { get; set; } = Enumerable.Empty<CreateReportTableRequest>();
}
