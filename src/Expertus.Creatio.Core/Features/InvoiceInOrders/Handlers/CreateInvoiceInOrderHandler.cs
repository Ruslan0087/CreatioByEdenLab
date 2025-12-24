using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.InvoiceInOrders.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.InvoiceInOrders.Handlers;

public class CreateInvoiceInOrderHandler : IRequestHandler<CreateInvoiceInOrderCommand, string>
{
    private readonly IDbContext _dbContext;
    private readonly ISysSettingsService _sysSettingsService;

    public CreateInvoiceInOrderHandler(
        IDbContext dbContext,
        ISysSettingsService sysSettingsService)
    {
        _dbContext = dbContext;
        _sysSettingsService = sysSettingsService;
    }

    public async Task<string> Handle(CreateInvoiceInOrderCommand request, CancellationToken cancellationToken)
    {
        var pdfApiUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.PdfApiUrl);
        var invoiceUrl = $"{pdfApiUrl}/api/v1/invoices/site/pdf?templateId={request.TemplateId}&orderId={request.OrderId}";
        var invoiceInOrder = new EdlInvoiceInOrder
        {
            OrderId = request.OrderId,
            InvoiceURL = invoiceUrl
        };
        _dbContext.InvoiceInOrders.Add(invoiceInOrder);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return invoiceUrl;
    }
}
