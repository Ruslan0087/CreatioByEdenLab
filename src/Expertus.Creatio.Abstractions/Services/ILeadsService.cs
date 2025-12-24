using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface ILeadsService
{
    Task ArchiveAsync(CancellationToken cancellationToken = default);
}
