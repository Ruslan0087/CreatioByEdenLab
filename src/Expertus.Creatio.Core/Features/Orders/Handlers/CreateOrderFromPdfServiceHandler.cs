using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Id3;
using Expertus.Creatio.Data.Orders;
using Expertus.Creatio.Data.PdfService;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Orders.Handlers;

public class CreateOrderFromPdfServiceHandler : IRequestHandler<CreateOrderFromPdfServiceCommand, CreateOrderFromPdfServiceResult>
{
    private readonly IDbContext _dbContext;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly IDateTimeService _dateTimeService;

    public CreateOrderFromPdfServiceHandler(
        IDbContext dbContext,
        ISysSettingsService sysSettingsService,
        IDateTimeService dateTimeService)
    {
        _dbContext = dbContext;
        _sysSettingsService = sysSettingsService;
        _dateTimeService = dateTimeService;
    }

    public async Task<CreateOrderFromPdfServiceResult> Handle(CreateOrderFromPdfServiceCommand request, CancellationToken cancellationToken)
    {
        var mailingParams = await _dbContext.CampaignParameterInMailings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.CampaignParameterId, cancellationToken);
        if (mailingParams is null)
        {
            throw new BusinessException($"Mailing params with Id {request.CampaignParameterId} not exists!");
        }

        var order = await CreateOrderAsync(request, mailingParams.LotId, mailingParams.Campaign!, cancellationToken);
        var productsAmount = await CreateOrderProductsAsync(order.Id, mailingParams.LotId!.Value, request.ContactId, mailingParams.StartDate, cancellationToken);
        SetCalculatedSumAmount(order, productsAmount);
        CreateInvoiceInOrderAsync(order.Id, request.ContactId, mailingParams.MailingId!);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new CreateOrderFromPdfServiceResult
        {
            OrderId = order.Id,
            SysModuleReportId = mailingParams.SysModuleReportId!.Value
        };
    }

    private async Task<Order> CreateOrderAsync(CreateOrderFromPdfServiceCommand request, Guid? lotId, string campaignName, CancellationToken cancellationToken)
    {
        var organization = await GetBtcLotOrganizationAsync(lotId, cancellationToken);
        var order = new Order
        {
            ContactId = request.ContactId,
            OwnerId = _sysSettingsService.GetValue<Guid>(SysSettingsConst.PdfServiceOrderOwner),
            BtcOrderStageId = DbConst.Orders.Stages.InvoiceSent,
            BtcContactEmailLookId = await GetContactEmailAsync(request.ContactId),
            PaymentStatusId = DbConst.Payments.Statuses.PaymentWaiting,
            BtcOrganizationId = organization,
            BtcOurDetailsId = await FetchOurDetailsIdAsync(organization, cancellationToken),
            BtcPaymentMethodId = DbConst.Payments.Methods.Advance,
            EdlCampaign = campaignName,
            SourceOrderId = DbConst.Orders.Sources.Campaign,
            BtcDateFrom = _dateTimeService.UserTime
        };
        _dbContext.Orders.Add(order);
        return order;
    }

    private async Task<CreateOrderAmountDto> CreateOrderProductsAsync(Guid orderId, Guid lotId, Guid contactId, DateTime? startDate, CancellationToken cancellationToken)
    {
        var lot = await _dbContext.Lots
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == lotId, cancellationToken);
        if (lot is null)
        {
            throw new BusinessException($"Lot with {lotId} Id doesn't exist", Id3Constants.ErrorCodes.LotNotExists);
        }

        var mainDials = await FetchMainDialsAsync(lot.Id, cancellationToken);
        var result = new CreateOrderAmountDto();
        foreach (var mainDial in mainDials)
        {
            var orderProduct = new OrderProduct
            {
                OrderId = orderId,
                BtcAddedFromProductSelection = true,
                BtcContactId = contactId,
                BtcDiplomReceiverId = contactId,
                BtcReceiverId = contactId
            };
            MapOrderProductFromMainDial(orderProduct, mainDial);
            MapOrderProductFromProduct(orderProduct, mainDial.BtcNomenclature);
            MapOrderProductFromLot(orderProduct, lot);
            await SetOrderProductDatesAsync(orderProduct, mainDial, startDate, cancellationToken);

            var emailCommunication = await FindContactEmailCommunicationAsync(contactId, cancellationToken);
            orderProduct.BtcContactEmailLookId = emailCommunication?.Id;
            orderProduct.BtcContactEmail = emailCommunication?.Number;

            _dbContext.OrderProducts.Add(orderProduct);

            result.SumAmount += orderProduct.Amount;
            result.SumAmountVat += orderProduct.TaxAmount;
            result.SumAmountWithoutVat += orderProduct.BtcPriceWithoutVAT;
        }

        return result;
    }

    private void SetCalculatedSumAmount(Order order, CreateOrderAmountDto orderAmount)
    {
        order.Amount = orderAmount.SumAmount;
        order.BtcVATSum = orderAmount.SumAmountVat;
        order.BtcSummWithoutVAT = orderAmount.SumAmountWithoutVat;
    }

    private async Task<IEnumerable<BtcMainDial>> FetchMainDialsAsync(Guid lotId, CancellationToken cancellationToken)
    {
        return await _dbContext.MainDials
            .AsNoTracking()
            .Include(x => x.BtcNomenclature)
            .Include(x => x.BtcNomenclature!.BtcLeadProduct)
            .Where(x => x.BtcLotVNaboreId == lotId && x.BtcNomenclatureId != null)
            .ToListAsync(cancellationToken);
    }

    private void MapOrderProductFromMainDial(OrderProduct orderProduct, BtcMainDial mainDial)
    {
        orderProduct.Quantity = mainDial.BtcNumber;
        orderProduct.Price = mainDial.BtcOldPrice;
        orderProduct.DiscountPercent = mainDial.BtcDiscountPercentage;
        orderProduct.DiscountAmount = mainDial.BtcDiscountSum;
        orderProduct.BtcNacinca1 = mainDial.BtcNacinca1;
        orderProduct.BtcNacinca2 = mainDial.BtcNacinca2;
        orderProduct.BtcPeriod = mainDial.BtcPeriod;
        orderProduct.BtcPeriodPlus = mainDial.BtcPeriodPlus;
        orderProduct.BtcAccessCode = mainDial.BtcComponentAccessCode;
        orderProduct.UnitId = mainDial.BtcLotUnitId;
        orderProduct.BtcVATId = mainDial.BtcPDVId;
        orderProduct.Amount = mainDial.BtcPriceWithPDV;
        orderProduct.TaxAmount = mainDial.BtcSumPDV;
        orderProduct.BtcPriceWithoutVAT = mainDial.BtcPriceWithPDV - mainDial.BtcSumPDV;
        orderProduct.BtcInterval = mainDial.BtcInterval;
    }

    private void MapOrderProductFromProduct(OrderProduct orderProduct, Product? product)
    {
        orderProduct.ProductId = product?.Id;
        orderProduct.BtcFullName = product?.BtcFullName;
        orderProduct.BtcProductTypeId = product?.BtcProductTypeId;
    }

    private void MapOrderProductFromLot(OrderProduct orderProduct, BtcLot lot)
    {
        orderProduct.BtcLotId = lot.Id;
        orderProduct.BtcSpecialIssue = lot.BtcLotSpecial;
        orderProduct.BtcAction = lot.BtcLotAction;
    }

    private async Task<Guid?> FetchMainProductTypeIdAsync(Guid? productId, CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Where(x => x.Id == productId)
            .Select(x => x.BtcMainProductTypeId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task SetOrderProductDatesAsync(
        OrderProduct orderProduct,
        BtcMainDial mainDial,
        DateTime? startDate,
        CancellationToken cancellationToken)
    {
        orderProduct.BtcDateStart = startDate;
        var productTypeId = mainDial.BtcNomenclature?.BtcProductTypeId;
        var productFormatId = mainDial.BtcNomenclature?.BtcLeadProduct?.BtcFormatProductId;
        var mainProductTypeId = await FetchMainProductTypeIdAsync(
            mainDial.BtcNomenclature?.BtcLeadProduct?.BtcMainProduct2Id,
            cancellationToken);
        var seminarsFormats = new Guid?[]
        {
            DbConst.Products.Formats.OnlineSeminar,
            DbConst.Products.Formats.OnlineSeminarRecording,
            DbConst.Products.Formats.OfflineSeminar,
            DbConst.Products.Formats.OfflineSeminarKyiv,
            DbConst.Products.Formats.OfflineSeminarUkraine,
            DbConst.Products.Formats.OnlineSeminar
        };
        if (mainProductTypeId == DbConst.Products.MainProductTypes.Seminars &&
            productTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
            seminarsFormats.Contains(productFormatId))
        {
            var monthsCount = _sysSettingsService.GetValue<int>(SysSettingsConst.BtcNumberOfMonthsForSeminars);
            orderProduct.BtcDateFinish = startDate?.AddMonths(monthsCount);
        }
    }

    private void CreateInvoiceInOrderAsync(Guid orderId, Guid clientId, string mailingId)
    {
        var pdfApiUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.PdfApiUrl);
        var invoiceUrl = $"{pdfApiUrl}/api/v1/invoices/marketing/pdf?clientId={clientId}&requestId={mailingId}";
        var invoiceInOrder = new EdlInvoiceInOrder()
        {
            OrderId = orderId,
            InvoiceURL = invoiceUrl
        };
        _dbContext.InvoiceInOrders.Add(invoiceInOrder);
    }

    private async Task<Guid?> GetContactEmailAsync(Guid? contactId)
    {
        var communicationId = await _dbContext.ContactCommunications
            .Where(x => x.ContactId == contactId &&
                        x.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail)
            .Select(x => x.Id)
            .FirstOrDefaultAsync();
        return communicationId == Guid.Empty ? null : communicationId;
    }

    private async Task<ContactCommunication?> FindContactEmailCommunicationAsync(Guid contactId, CancellationToken cancellationToken)
    {
        return await _dbContext.ContactCommunications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ContactId == contactId && x.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail,
                cancellationToken);
    }

    private async Task<Guid?> GetBtcLotOrganizationAsync(Guid? lotId, CancellationToken cancellationToken)
    {
        return await _dbContext.BtcLotOrganizations
            .AsNoTracking()
            .Where(x => x.BtcBtcLotId == lotId && x.IsOnlineSaleAllowed)
            .Select(x => x.BtcOrganizationId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task<Guid?> FetchOurDetailsIdAsync(Guid? accountId, CancellationToken cancellationToken)
    {
        if (accountId is null)
        {
            return null;
        }

        var recordId = await _dbContext.AccountBillingInfos
            .AsNoTracking()
            .Where(x => x.AccountId == accountId && x.EdlIsMain)
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
        return recordId != Guid.Empty ? recordId : null;
    }
}
