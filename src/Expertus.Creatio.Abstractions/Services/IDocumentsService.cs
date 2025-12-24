using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IDocumentsService
{
    Task PreparePrintFormDocumentAsync(
        Guid printFormId, Guid recordId, Guid fileExtensionId, CancellationToken cancellationToken = default);
}
