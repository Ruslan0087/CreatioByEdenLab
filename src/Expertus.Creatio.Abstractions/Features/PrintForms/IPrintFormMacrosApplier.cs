using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Features.PrintForms;

public interface IPrintFormMacrosApplier
{
    Task<byte[]> Apply(Guid recordId, byte[] sourceFile);
}
