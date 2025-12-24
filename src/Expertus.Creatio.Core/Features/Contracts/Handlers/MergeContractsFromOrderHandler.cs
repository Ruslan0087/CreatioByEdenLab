using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Contracts;
using Expertus.Creatio.Data.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Contracts.Handlers;

public class MergeContractsFromOrderHandler
    : IRequestHandler<MergeContractsFromOrderCommand, IEnumerable<IDictionary<string, object>>>
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<MergeContractsFromOrderHandler> _logger;

    public MergeContractsFromOrderHandler(IDbContext dbContext, ILogger<MergeContractsFromOrderHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IEnumerable<IDictionary<string, object>>> Handle(
        MergeContractsFromOrderCommand command,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Start processing MergeContractsFromOrder for Order: {OrderId}", command.OrderId);
        var allOrderProduct = await FetchOrderProductsAsync(command.OrderId, cancellationToken);
        if (!allOrderProduct.Any())
        {
            _logger.LogWarning("No order products found for OrderId: {OrderId}", command.OrderId);
            return Enumerable.Empty<IDictionary<string, object>>();
        }

        var order = await FetchOrderAsync(command.OrderId, cancellationToken);
        var products = await FetchProductsAsync(cancellationToken);
        var result = new List<IEnumerable<IDictionary<string, object>>>();
        var createdContracts = new List<Contract>();

        var contractsSubscribeWithoutDate = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                    y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Prepayment &&
                    y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.PrintedVersion &&
                    y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Periodicals) &&
                order.Account?.BtcEnterpriseTypeId == DbConst.Accounts.EnterpriseTypes.Budget);
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsSubscribeWithoutDate,
            new OrderContractSourceData(order, "Договір підписки без дат ", DbConst.Contracts.Types.Workshops, ContractKind.SubscriptionAgreementWithoutDates),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsSubscribeWithoutDate");

        var contractsSubscribe = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                    y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Prepayment &&
                    y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.PrintedVersion &&
                    y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Periodicals) &&
                order.Account?.BtcEnterpriseTypeId != DbConst.Accounts.EnterpriseTypes.Budget);
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsSubscribe,
            new OrderContractSourceData(order, "Договір підписки ", DbConst.Contracts.Types.Workshops, ContractKind.SubscriptionAgreement),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsSubscribe");

        var contractsLicenseElectronic = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Main &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.ElectronicVersion &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Periodicals));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsLicenseElectronic,
            new OrderContractSourceData(order, "Договір ліцензії ", DbConst.Contracts.Types.ElectronicProduct, ContractKind.LicenseAgreementElectronic),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsLicenseElectronic");

        var contractsSubscribeWithoutDateElectronic = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Alternative &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.ElectronicVersion &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Periodicals));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsSubscribeWithoutDateElectronic,
            new OrderContractSourceData(order, "Договір підписки без дат ", DbConst.Contracts.Types.Workshops, ContractKind.SubscriptionAgreementWithoutDatesElectronic),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsSubscribeWithoutDateElectronic");

        var contractsFavor = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.AlternativeService &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.ElectronicVersion &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Periodicals));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsFavor,
            new OrderContractSourceData(order, "Договір послуги ", DbConst.Contracts.Types.ServiceContract, ContractKind.ServiceAgreementElectronic),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsFavor");

        var contractsLicenseHelpSystem = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Main &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.ReferenceSystem &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.HelpSystems));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsLicenseHelpSystem,
            new OrderContractSourceData(order, "Договір ліцензії ", DbConst.Contracts.Types.ElectronicProduct, ContractKind.LicenseAgreementHelpSystem),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsLicenseHelpSystem");

        var contractsSubscribeWithoutDateHelpSystem = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Alternative &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.ReferenceSystem &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.HelpSystems));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsSubscribeWithoutDateHelpSystem,
            new OrderContractSourceData(order, "Договір підписки без дат ", DbConst.Contracts.Types.Workshops, ContractKind.SubscriptionAgreementWithoutDatesHelpSystem),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsSubscribeWithoutDateHelpSystem");

        var contractsFavorHelpSystem = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.AlternativeService &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.ReferenceSystem &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.HelpSystems));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsFavorHelpSystem,
            new OrderContractSourceData(order, "Договір послуги ", DbConst.Contracts.Types.ServiceContract, ContractKind.ServiceAgreementHelpSystem),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsFavorHelpSystem");

        var contractsRecordingSeminars = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OnlineSeminarRecording &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Seminars));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsRecordingSeminars,
            new OrderContractSourceData(order, "Договір семінари запис ", DbConst.Contracts.Types.PrintedPeriodical, ContractKind.SeminarsAgreementRecord),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsRecordingSeminars");

        var contractsOnlineSeminars = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OnlineSeminar &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Seminars));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsOnlineSeminars,
            new OrderContractSourceData(order, "Договір семінари онлайн ", DbConst.Contracts.Types.PrintedPeriodical, ContractKind.SeminarsAgreementOnline),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsOnlineSeminars");

        var contractsOfflineSeminarsAbroad = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OfflineSeminar &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Seminars));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsOfflineSeminarsAbroad,
            new OrderContractSourceData(order, "Договір семінари офлайн зарубіж ", DbConst.Contracts.Types.PrintedPeriodical, ContractKind.SeminarsAgreementOfflineAbroad),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsOfflineSeminarsAbroad");

        var contractsOfflineSeminarsUkraine = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OfflineSeminarUkraine &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Seminars));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsOfflineSeminarsUkraine,
            new OrderContractSourceData(order, "Договір семінари офлайн, Україна ", DbConst.Contracts.Types.PrintedPeriodical, ContractKind.SeminarsAgreementOfflineUkraine),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsOfflineSeminarsUkraine");

        var contractsOfflineSeminarsKyiv = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OfflineSeminarKyiv &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Seminars));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsOfflineSeminarsKyiv,
            new OrderContractSourceData(order, "Договір семінари офлайн, Київ ", DbConst.Contracts.Types.PrintedPeriodical, ContractKind.SeminarsAgreementOfflineKyiv),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsOfflineSeminarsKyiv");

        var contractsLicensePaymentInInstallments = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                    y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Main &&
                    y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OnlineSchool &&
                    y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Schools) &&
                order.BtcPaymentMethodId == DbConst.Payments.Methods.InstallmentPayment);
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsLicensePaymentInInstallments,
            new OrderContractSourceData(order, "Договір ліцензії оплата частинами ", DbConst.Contracts.Types.ElectronicProduct, ContractKind.LicenseAgreementPaymentInParts),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsLicensePaymentInInstallments");

        var contractsLicenseAdvance = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                    y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Main &&
                    y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OnlineSchool &&
                    y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Schools) &&
                order.BtcPaymentMethodId == DbConst.Payments.Methods.Advance);
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsLicenseAdvance,
            new OrderContractSourceData(order, "Договір ліцензії Авансова ", DbConst.Contracts.Types.ElectronicProduct, ContractKind.AdvanceLicenseAgreement),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsLicenseAdvance");

        var contractsLicensePostpaid = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                    y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.Main &&
                    y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OnlineSchool &&
                    y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Schools) &&
                order.BtcPaymentMethodId == DbConst.Payments.Methods.Postpay);
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsLicensePostpaid,
            new OrderContractSourceData(order, "Договір ліцензії Постоплата ", DbConst.Contracts.Types.ElectronicProduct, ContractKind.PostpaidLicenseAgreement),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsLicensePostpaid");

        var contractsSchool = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.SchoolServices &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OnlineSchool &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Schools));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsSchool,
            new OrderContractSourceData(order, "Договір послуги ", DbConst.Contracts.Types.ServiceContract, ContractKind.ServiceAgreementSchools),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsSchool");

        var contractsSchoolSeminars = allOrderProduct
            .Where(x => products.Any(y => y.Id == x.ProductId &&
                y.BtcProductTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
                y.BtcLeadProduct?.BtcFormatProductId == DbConst.Products.Formats.OnlineSchool &&
                y.BtcLeadProduct?.BtcMainProduct2?.BtcMainProductTypeId == DbConst.Products.MainProductTypes.Schools));
        result.Add(await MergeContractsAsync(
            createdContracts,
            contractsSchoolSeminars,
            new OrderContractSourceData(order, "Договір школи-сенінару ", DbConst.Contracts.Types.SchoolContract, ContractKind.SchoolSeminarAgreement),
            cancellationToken));
        _logger.LogInformation("Finished searching contractsSchoolSeminars");
        var stopwatch = Stopwatch.StartNew();
        _logger.LogInformation("Before save data");
        await _dbContext.SaveChangesAsync(cancellationToken);
        stopwatch.Stop();
        _logger.LogInformation("Finish save data, time: {Elapsed}ms", stopwatch.ElapsedMilliseconds);
        _logger.LogInformation("Completed MergeContractsFromOrder for OrderId: {OrderId}", command.OrderId);
        return result.SelectMany(x => x);
    }

    private async Task<IEnumerable<IDictionary<string, object>>> MergeContractsAsync(
        IList<Contract> createdContracts,
        IEnumerable<OrderProduct> orderProducts,
        OrderContractSourceData sourceData,
        CancellationToken cancellationToken)
    {
        if (!orderProducts.Any())
        {
            return Enumerable.Empty<IDictionary<string, object>>();
        }

        var result = new List<Dictionary<string, object>>();
        foreach (var orderProduct in orderProducts)
        {
            var contract = await MergeContractAsync(createdContracts, orderProduct, sourceData, cancellationToken);
            if (createdContracts.All(x => x.Id != contract.Id))
            {
                createdContracts.Add(contract);
            }

            if (!result.Any(x => x.ContainsValue(contract.Id)))
            {
                result.Add(new Dictionary<string, object>
                {
                    ["ContractId"] = contract.Id,
                    ["Index"] = (int)sourceData.Index
                });
            }

            orderProduct.ContractId = contract.Id;
        }

        return result;
    }

    private async Task<Contract> MergeContractAsync(
        IList<Contract> createdContracts,
        OrderProduct orderProduct,
        OrderContractSourceData sourceData,
        CancellationToken cancellationToken)
    {
        var orderContactId = sourceData.Order.ContactId;
        var contract = FindInCreatedContracts(orderContactId, createdContracts, orderProduct, sourceData.ContractTypeId) ??
            await FindContractByConsigneeAsync(orderContactId, orderProduct, sourceData.ContractTypeId, cancellationToken);
        if (contract is null && orderProduct.ContractId is null)
        {
            contract = await _dbContext.Contracts.FirstOrDefaultAsync(
                x => x.BtcOrderId == sourceData.Order.Id && x.StateId == DbConst.Contracts.States.Canceled,
                cancellationToken: cancellationToken);
            if (contract is not null)
            {
                contract.StateId = DbConst.Contracts.States.Draft;
            }
        }

        if (contract is null)
        {
            contract = new Contract();
            _dbContext.Contracts.Add(contract);
        }

        contract.Number = sourceData.Order.Number;
        contract.OwnerId = sourceData.Order.OwnerId;
        contract.BtcPrintContract = sourceData.PrintName + sourceData.Order.BtcOrganization!.AlternativeName;
        contract.BtcOrderId = sourceData.Order.Id;
        contract.BtcContractContractTypeId = sourceData.ContractTypeId;
        contract.BtcPaymentScenarioId = sourceData.Order.BtcPaymentMethodId;
        contract.EndDate = sourceData.Order.BtcContractDate;
        contract.BtcPaymentDate1 = sourceData.Order.BtcDatePaymentOfParts1;
        contract.BtcPaymentDate2 = sourceData.Order.BtcDatePaymentOfParts2;
        contract.BtcPaymentDate3 = sourceData.Order.BtcDatePaymentOfParts3;
        contract.BtcPaymentDatePostoplata = sourceData.Order.BtcDateGaranty;
        contract.BtcPaymentDateAvans = sourceData.Order.BtcPlanDate;
        contract.AccountId = sourceData.Order.AccountId;
        contract.CustomerBillingInfoId = sourceData.Order.BtcClientDetailsId;
        contract.BtcContactId = sourceData.Order.ContactId;
        contract.OurCompanyId = sourceData.Order.BtcOrganizationId;
        contract.SupplierBillingInfoId = sourceData.Order.BtcOurDetailsId;
        contract.BtcGuarantee = sourceData.Order.BtcIsWarranty;
        contract.StartDate = sourceData.Order.BtcDateFrom;
        if (orderProduct.BtcReceiverId is not null)
        {
            contract.BtcConsigneeId = orderProduct.BtcReceiverId;
            contract.EdlConsigneeAccountId = null;
        }
        else if (orderProduct.BtcReceiver2Id is not null)
        {
            contract.EdlConsigneeAccountId = orderProduct.BtcReceiver2Id;
            contract.BtcConsigneeId = null;
        }
        else
        {
            contract.BtcConsigneeId = orderContactId;
            contract.EdlConsigneeAccountId = null;
        }

        return contract;
    }

    private async Task<ICollection<OrderProduct>> FetchOrderProductsAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.OrderProducts
            .Where(x => x.OrderId == orderId)
            .ToListAsync(cancellationToken: cancellationToken);
    }

    private async Task<ICollection<Product>> FetchProductsAsync(
        CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .AsNoTracking()
            .Include(x => x.BtcLeadProduct)
            .Include(x => x.BtcLeadProduct!.BtcMainProduct2)
            .ToListAsync(cancellationToken: cancellationToken);
    }

    private async Task<Order> FetchOrderAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Orders.AsNoTracking()
            .Include(x => x.Account)
            .Include(x => x.BtcOrganization)
            .FirstAsync(x => x.Id == orderId, cancellationToken);
    }

    private async Task<Contract?> FindContractByConsigneeAsync(
        Guid? orderContactId,
        OrderProduct orderProduct,
        Guid contractTypeId,
        CancellationToken cancellationToken)
    {
        if (orderProduct.BtcReceiverId is not null)
        {
            return await _dbContext.Contracts
                .FirstOrDefaultAsync(
                    x => x.BtcOrderId == orderProduct.OrderId &&
                        x.BtcConsigneeId == orderProduct.BtcReceiverId &&
                        x.BtcContractContractTypeId == contractTypeId &&
                        x.StateId != DbConst.Contracts.States.Canceled,
                    cancellationToken);
        }

        if (orderProduct.BtcReceiver2Id is not null)
        {
            return await _dbContext.Contracts
                .FirstOrDefaultAsync(
                    x => x.BtcOrderId == orderProduct.OrderId &&
                        x.EdlConsigneeAccountId == orderProduct.BtcReceiver2Id &&
                        x.BtcContractContractTypeId == contractTypeId &&
                        x.StateId != DbConst.Contracts.States.Canceled,
                    cancellationToken);
        }

        if (orderContactId is null)
        {
            return null;
        }

        return await _dbContext.Contracts
            .FirstOrDefaultAsync(
                x => x.BtcOrderId == orderProduct.OrderId &&
                    x.BtcConsigneeId == orderContactId &&
                    x.BtcContractContractTypeId == contractTypeId &&
                    x.StateId != DbConst.Contracts.States.Canceled,
                cancellationToken);
    }

    private Contract? FindInCreatedContracts(
        Guid? orderContactId,
        IList<Contract> createdContracts,
        OrderProduct orderProduct,
        Guid contractTypeId)
    {
        if (orderProduct.BtcReceiverId is not null)
        {
            return createdContracts
                .FirstOrDefault(
                    x => x.BtcOrderId == orderProduct.OrderId &&
                        x.BtcConsigneeId == orderProduct.BtcReceiverId &&
                        x.BtcContractContractTypeId == contractTypeId &&
                        x.StateId != DbConst.Contracts.States.Canceled);
        }

        if (orderProduct.BtcReceiver2Id is not null)
        {
            return createdContracts
                .FirstOrDefault(
                    x => x.BtcOrderId == orderProduct.OrderId &&
                        x.EdlConsigneeAccountId == orderProduct.BtcReceiver2Id &&
                        x.BtcContractContractTypeId == contractTypeId &&
                        x.StateId != DbConst.Contracts.States.Canceled);
        }

        if (orderContactId is null)
        {
            return null;
        }

        return createdContracts
            .FirstOrDefault(
                x => x.BtcOrderId == orderProduct.OrderId &&
                    x.BtcConsigneeId == orderContactId &&
                    x.BtcContractContractTypeId == contractTypeId &&
                    x.StateId != DbConst.Contracts.States.Canceled);
    }
}
