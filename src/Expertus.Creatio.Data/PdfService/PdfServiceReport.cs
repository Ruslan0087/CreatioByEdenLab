namespace Expertus.Creatio.Data.PdfService;
public class PdfServiceReport
{
    public Guid Id { get; set; }
    public string? Caption { get; set; }
    public string? Entity { get; set; }
    public byte[]? File { get; set; }
    public IEnumerable<PdfServiceReportEntityColumn> Columns { get; set; } = Enumerable.Empty<PdfServiceReportEntityColumn>();
    public IEnumerable<PdfServiceReportTable> Tables { get; set; } = Enumerable.Empty<PdfServiceReportTable>();
}
