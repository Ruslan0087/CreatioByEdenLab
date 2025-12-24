using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface IContactsRepository
{
    Task<int> IncrementUserIdAsync(CancellationToken cancellationToken = default);
}
