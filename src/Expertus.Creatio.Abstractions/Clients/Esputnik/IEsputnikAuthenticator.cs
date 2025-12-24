using Expertus.Creatio.Data.Integrations.Esputnik;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Clients.Esputnik;

public interface IEsputnikAuthenticator
{
    Task<EsputnikAuthData> GetEsputnikAuthAsync(Guid accountId, CancellationToken cancellationToken);
    Task RevokeAsync(Guid accountId);
}
