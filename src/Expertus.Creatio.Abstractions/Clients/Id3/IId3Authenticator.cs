using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Clients.Id3;

public interface IId3Authenticator
{
    Task<string> AuthenticateAsync(CancellationToken cancellationToken);
}
