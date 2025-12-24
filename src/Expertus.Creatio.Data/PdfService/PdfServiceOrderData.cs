namespace Expertus.Creatio.Data.PdfService;

public class PdfServiceOrderData
{
    public Guid Id { get; set; }
    public Guid ReportId { get; set; }
    public Dictionary<string, object> Columns { get; set; } = default!;
    public IEnumerable<PdfServiceOrderTableData> Tables { get; set; } = default!;
}
