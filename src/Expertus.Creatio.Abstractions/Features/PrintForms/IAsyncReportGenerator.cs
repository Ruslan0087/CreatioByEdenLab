using Expertus.Creatio.Data.PrintForms;
using System;
using System.Threading.Tasks;
using Terrasoft.Core;

namespace Expertus.Creatio.Abstractions.Features.PrintForms;

public interface IAsyncReportGenerator
{
    Task<PrintFormData> GenerateAsync(UserConnection userConnection, Guid reportTemplateId, Guid recordId);
}
