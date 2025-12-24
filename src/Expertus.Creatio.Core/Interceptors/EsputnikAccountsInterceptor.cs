using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions.Clients.Esputnik;
using Expertus.Creatio.Data.Entities;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class EsputnikAccountsInterceptor : BaseEntityInterceptor<EdlEsputnikAccount>
{
    private readonly IEsputnikAuthenticator _esputnikAuthenticator;

    public EsputnikAccountsInterceptor(IEsputnikAuthenticator esputnikAuthenticator)
    {
        _esputnikAuthenticator = esputnikAuthenticator;
    }

    public override async ValueTask AfterSaveAsync(EdlEsputnikAccount entity)
    {
        await _esputnikAuthenticator.RevokeAsync(entity.Id);
    }
}
