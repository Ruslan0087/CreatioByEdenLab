using System;

namespace Expertus.Creatio.Abstractions.Features.PrintForms;

public interface IPrintFormMacrosApplierFactory
{
    IPrintFormMacrosApplier? Create(Guid templateId);
}
