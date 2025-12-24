using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    public class ArchivingLeadsUserTaskRequest : IUserTaskRequest<bool>
    {
    }

    public class ArchivingLeadsUserTask : IUserTaskRequestHandler<ArchivingLeadsUserTaskRequest, bool>
    {
        private readonly ILeadsService _leadsService;

        public ArchivingLeadsUserTask(ILeadsService leadsService)
        {
            _leadsService = leadsService;
        }

        public async Task<bool> HandleAsync(
            ArchivingLeadsUserTaskRequest request,
            CancellationToken cancellationToken = default)
        {
            await _leadsService.ArchiveAsync(cancellationToken);
            return true;
        }
    }
}
