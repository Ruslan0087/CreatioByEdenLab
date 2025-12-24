using AutoMapper;
using Expertus.Creatio.Contracts.Public.PdfService;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Data.PdfService;

namespace Expertus.Creatio.Api.Mappings;

public class PdfServiceProfile : Profile
{
    public PdfServiceProfile()
    {
        CreateMap<PdfServiceOrderData, OrderDataRequest>();
        CreateMap<PdfServiceOrderTableData, OrderTableDataRequest>();

        CreateMap<PdfServiceReport, CreateReportRequest>();
        CreateMap<PdfServiceReportEntityColumn, CreateReportEntityColumnRequest>();
        CreateMap<PdfServiceReportTable, CreateReportTableRequest>();

        CreateMap<CreateOrderFromPdfServiceRequest, CreateOrderFromPdfServiceCommand>();
    }
}
