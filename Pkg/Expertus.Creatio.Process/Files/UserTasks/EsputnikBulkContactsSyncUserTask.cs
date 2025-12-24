using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    public class EsputnikBulkContactsSyncUserTaskRequest : IUserTaskRequest<bool>
    {
    }

    public sealed class EsputnikBulkContactsSyncUserTask : IUserTaskRequestHandler<EsputnikBulkContactsSyncUserTaskRequest, bool>
    {
        private readonly IEsputnikService _esputnikService;

        public EsputnikBulkContactsSyncUserTask(
            IEsputnikService esputnikService)
        {
            _esputnikService = esputnikService;
        }

        public async Task<bool> HandleAsync(
            EsputnikBulkContactsSyncUserTaskRequest request,
            CancellationToken cancellationToken = default)
        {
            await _esputnikService.AddUpdateContactsBulkAsync(cancellationToken);
            return true;
        }
    }
}
