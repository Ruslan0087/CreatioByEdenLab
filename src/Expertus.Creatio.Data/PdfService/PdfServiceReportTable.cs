namespace Expertus.Creatio.Data.PdfService;

public class PdfServiceReportTable
{
    public string? Entity { get; set; }
    public string? Caption { get; set; }
    public IEnumerable<PdfServiceReportEntityColumn> Columns { get; set; } = new List<PdfServiceReportEntityColumn>();
}
