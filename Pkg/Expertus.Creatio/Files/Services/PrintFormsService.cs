using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Exceptions;
using Expertus.Creatio.Abstractions.Features.PrintForms;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.PrintForms;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Services
{
    public class PrintFormsService : IPrintFormsService
    {
        private readonly IAsyncReportGenerator _reportGenerator;
        private readonly IPrintFormMacrosApplierFactory _macrosApplierFactory;
        private readonly IUserContext _userContext;

        public PrintFormsService(
            IAsyncReportGenerator reportGenerator,
            IPrintFormMacrosApplierFactory macrosApplierFactory,
            IUserContext userContext)
        {
            _reportGenerator = reportGenerator;
            _macrosApplierFactory = macrosApplierFactory;
            _userContext = userContext;
        }

        public async Task<PrintFormData> GenerateAsync(Guid reportTemplateId, Guid recordId)
        {
            try
            {
                var result = await _reportGenerator.GenerateAsync(_userContext.Connection, reportTemplateId, recordId);
                var macrosApplier = _macrosApplierFactory.Create(reportTemplateId);

                return macrosApplier == null
                    ? result
                    : new PrintFormData(result.Caption, await macrosApplier.Apply(recordId, result.Data), result.Format);
            }
            catch (Terrasoft.Common.ItemNotFoundException)
            {
                throw new EntityNotFoundException(nameof(SysModuleReport), reportTemplateId);
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }
        }
    }
}
