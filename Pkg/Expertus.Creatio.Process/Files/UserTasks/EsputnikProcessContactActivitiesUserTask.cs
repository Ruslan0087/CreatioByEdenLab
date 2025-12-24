using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using System;
using System.Threading.Tasks;
using System.Threading;

namespace Expertus.Creatio.Process.UserTasks
{
    public class EsputnikProcessContactActivitiesUserTaskRequest : IUserTaskRequest<bool>
    {
        public DateTime DateFrom { get; }

        public EsputnikProcessContactActivitiesUserTaskRequest(DateTime dateFrom)
        {
            DateFrom = dateFrom;
        }
    }

    public class EsputnikProcessContactActivitiesUserTask
        : IUserTaskRequestHandler<EsputnikProcessContactActivitiesUserTaskRequest, bool>
    {
        private readonly IEsputnikService _esputnikService;

        public EsputnikProcessContactActivitiesUserTask(IEsputnikService esputnikService)
        {
            _esputnikService = esputnikService;
        }

        public async Task<bool> HandleAsync(
            EsputnikProcessContactActivitiesUserTaskRequest request,
            CancellationToken cancellationToken = default)
        {
            await _esputnikService.ProcessContactActivitiesAsync(request.DateFrom.ToUniversalTime(), cancellationToken);
            return true;
        }
    }
}
