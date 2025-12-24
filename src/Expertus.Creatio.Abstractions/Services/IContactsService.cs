using Expertus.Creatio.Data.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IContactsService
{
    Task SetUserIdAsync(Contact contact, CancellationToken cancellationToken = default);
}
