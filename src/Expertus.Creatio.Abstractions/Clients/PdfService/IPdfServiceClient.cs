using Expertus.Creatio.Data.PdfService;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Clients.PdfService;

public interface IPdfServiceClient
{
    Task SendOrderDataAsync(PdfServiceOrderData data);

    Task SendReportAsync(PdfServiceReport report);

    Task DeleteReportAsync(Guid reportId);
}
