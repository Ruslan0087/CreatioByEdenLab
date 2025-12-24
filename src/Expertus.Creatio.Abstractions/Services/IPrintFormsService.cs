using Expertus.Creatio.Data.PrintForms;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IPrintFormsService
{
    Task<PrintFormData> GenerateAsync(Guid reportTemplateId, Guid recordId);
}
