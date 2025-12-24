namespace Expertus.Creatio.Data.PdfService;

public class PdfServiceOrderTableData
{
    public string EntityName { get; set; } = default!;
    public string ReportTableCaption { get; set; } = default!;
    public IEnumerable<Dictionary<string, object>> Rows { get; set; } = default!;
}
