using Expertus.Creatio.Abstractions.Features.PrintForms;
using Expertus.Creatio.Core.Features.PrintForms;
using Expertus.Creatio.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Expertus.Creatio.Core.Factories;

public class PrintFormMacrosApplierFactory : IPrintFormMacrosApplierFactory
{
    private readonly IEnumerable<IPrintFormMacrosApplier> _printFormMacrosAppliers;

    public PrintFormMacrosApplierFactory(
        IEnumerable<IPrintFormMacrosApplier> printFormMacrosAppliers)
    {
        _printFormMacrosAppliers = printFormMacrosAppliers;
    }

    public IPrintFormMacrosApplier? Create(Guid templateId)
    {
        return templateId switch
        {
            _ when templateId == DbConst.SysModuleReports.ServiceContractFop =>
                _printFormMacrosAppliers.OfType<ServiceContractFopMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.InvoiceFop =>
                _printFormMacrosAppliers.OfType<InvoiceFopMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.InvoiceLlc =>
                _printFormMacrosAppliers.OfType<InvoiceLlcMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.PeriodicalsPurchaseContract =>
                _printFormMacrosAppliers.OfType<PeriodicalsPurchaseContractMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.AcceptanceActFop =>
                _printFormMacrosAppliers.OfType<AcceptanceActFopMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.SeminarsOfflineContract =>
                _printFormMacrosAppliers.OfType<SeminarsOfflineMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.SeminarsOnlineContract =>
                _printFormMacrosAppliers.OfType<SeminarsOnlineMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.SeminarsOfflineUkraineContract =>
                _printFormMacrosAppliers.OfType<SeminarsOfflineUkraineMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.SchoolSeminarContract =>
                _printFormMacrosAppliers.OfType<SchoolSeminarMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.DbLicenseAgreementExpertPlatforms =>
                _printFormMacrosAppliers.OfType<DbLicenseAgreementExpertPlatformsMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.Calculation =>
                _printFormMacrosAppliers.OfType<CalculationMacrosApplier>().First(),
            _ when templateId == DbConst.SysModuleReports.Waybill =>
                _printFormMacrosAppliers.OfType<WaybillMacrosApplier>().First(),
            _ => null
        };
    }
}
