using Edenlab.Creatio.Abstractions.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Contracts;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Orders.Handlers;

public class DetermineOrderPrintFormsHandler
    : IRequestHandler<DetermineOrderPrintFormsCommand, IEnumerable<IDictionary<string, object>>>
{
    private readonly IDbContext _dbContext;

    public DetermineOrderPrintFormsHandler(
        IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<IDictionary<string, object>>> Handle(
        DetermineOrderPrintFormsCommand request,
        CancellationToken cancellationToken)
    {
        var order = await _dbContext.Orders
            .AsNoTracking()
            .Include(x => x.BtcOrganization)
            .Include(x => x.Account)
            .FindAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            throw new EntityNotFoundException("Order", request.OrderId);
        }

        var printForms = new List<IDictionary<string, object>>();

        if (order.AccountId is not null)
        {
            printForms.AddRange(GetContractsPrintForms(request.Contracts, order));
        }

        printForms.AddRange(GetOrderPrintForms(order, request.Contracts));
        return printForms;
    }

    private IEnumerable<IDictionary<string, object>> GetContractsPrintForms(
        IEnumerable<IDictionary<string, object>> contracts, Order order)
    {
        var printForms = new List<IDictionary<string, object>>();
        foreach (var contract in contracts)
        {
            printForms.AddRange(GetContractPrintForms(contract, order));
        }

        return printForms;
    }

    private IEnumerable<IDictionary<string, object>> GetContractPrintForms(IDictionary<string, object> contract, Order order)
    {
        var printForms = new List<Guid>();
        var isAccountBudget = order.Account?.BtcBudget ?? false;
        var contractIndex = (ContractKind)contract["Index"];
        AddContractPrintFormsByIndex(printForms, order.BtcOrganization, isAccountBudget, contractIndex);
        if ((order.BtcOrganization?.IsIndividualEntrepreneur() ?? false) && isAccountBudget)
        {
            printForms.Add(DbConst.SysModuleReports.AcceptanceActFop);
        }

        foreach (var printFormId in printForms)
        {
            yield return new Dictionary<string, object>
            {
                ["RecordId"] = contract["ContractId"],
                ["PrintFormId"] = printFormId
            };
        }
    }

    private IEnumerable<IDictionary<string, object>> GetOrderPrintForms(Order order, IEnumerable<IDictionary<string, object>> contracts)
    {
        var printForms = new List<Guid>();

        if (order.BtcOrganizationId == DbConst.Accounts.ExpertusTEK && order.AccountId is not null)
        {
            var calculationContractKinds = new List<ContractKind>()
            {
                ContractKind.SeminarsAgreementOnline,
                ContractKind.SeminarsAgreementOfflineAbroad,
                ContractKind.SeminarsAgreementOfflineUkraine,
                ContractKind.SeminarsAgreementOfflineKyiv
            };

            if (contracts.Any(x => calculationContractKinds.Contains((ContractKind)x["Index"])))
            {
                printForms.Add(DbConst.SysModuleReports.Calculation);
            }
        }

        if (order.BtcPaymentMethodId == DbConst.Orders.PaymentMethods.Postpay)
        {
            printForms.Add(GetGuaranteeCardPrintForm(order.AccountId));
        }

        if (order.BtcOrganization?.IsIndividualEntrepreneur() ?? false)
        {
            printForms.Add(DbConst.SysModuleReports.InvoiceFop);
        }
        else if (order.BtcOrganization?.IsLimitedLiabilityCompany() ?? false)
        {
            printForms.Add(DbConst.SysModuleReports.InvoiceLlc);
        }

        foreach (var printFormId in printForms)
        {
            yield return new Dictionary<string, object>
            {
                ["RecordId"] = order.Id,
                ["PrintFormId"] = printFormId
            };
        }
    }

    private Guid GetGuaranteeCardPrintForm(Guid? accountId)
    {
        if (accountId is not null)
        {
            return DbConst.SysModuleReports.GuaranteeCardFop;
        }
        else
        {
            return DbConst.SysModuleReports.GuaranteeCard;
        }
    }

    private void AddContractPrintFormsByIndex(List<Guid> printForms, Account? organization, bool isBudgetAccount, ContractKind contractKind)
    {
        if (organization?.Id == DbConst.Accounts.ExpertusTEK)
        {
            AddContractExpertusTekPrintForms(printForms, contractKind, isBudgetAccount);
        }
        else if (organization?.Id == DbConst.Accounts.ExpertPlatforms)
        {
            AddContractExpertPlatformsPrintForms(printForms);
        }

        if (organization?.IsIndividualEntrepreneur() ?? false)
        {
            AddContractIndividualEntrepreneurPrintForms(printForms, contractKind);
        }
    }

    private void AddContractIndividualEntrepreneurPrintForms(List<Guid> printForms, ContractKind contractKind)
    {
        switch (contractKind)
        {
            case ContractKind.ServiceAgreementElectronic or ContractKind.ServiceAgreementHelpSystem
                or ContractKind.ServiceAgreementSchools:
                printForms.Add(DbConst.SysModuleReports.ServiceContractFop);
                break;
        }
    }

    private void AddContractExpertusTekPrintForms(List<Guid> printForms, ContractKind contractKind, bool isBudgetAccount)
    {
        switch (contractKind)
        {
            case ContractKind.SubscriptionAgreement:
                printForms.Add(DbConst.SysModuleReports.PeriodicalsPurchaseContract);
                if (isBudgetAccount)
                {
                    printForms.Add(DbConst.SysModuleReports.Waybill);
                }

                break;
            case ContractKind.SeminarsAgreementOfflineKyiv:
                printForms.Add(DbConst.SysModuleReports.SeminarsOfflineContract);
                break;
            case ContractKind.SeminarsAgreementOnline:
                printForms.Add(DbConst.SysModuleReports.SeminarsOnlineContract);
                break;
            case ContractKind.SeminarsAgreementOfflineUkraine:
                printForms.Add(DbConst.SysModuleReports.SeminarsOfflineUkraineContract);
                break;
            case ContractKind.SchoolSeminarAgreement:
                printForms.Add(DbConst.SysModuleReports.SchoolSeminarContract);
                break;
        }
    }

    private void AddContractExpertPlatformsPrintForms(List<Guid> printForms)
    {
        printForms.Add(DbConst.SysModuleReports.DbLicenseAgreementExpertPlatforms);
    }
}
