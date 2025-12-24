using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class EsputnikAddUpdateContactUserTaskCommand : IUserTaskRequest<(bool Success, string Error)>
    {
        public Guid ContactId { get; set; }
        public Guid? DirectionId { get; set; }
    }

    internal class EsputnikAddUpdateContactUserTask : IUserTaskRequestHandler<EsputnikAddUpdateContactUserTaskCommand, (bool Success, string Error)>
    {
        private readonly IEsputnikService _esputnikService;

        public EsputnikAddUpdateContactUserTask(IEsputnikService esputnikService)
        {
            _esputnikService = esputnikService;
        }

        public async Task<(bool Success, string Error)> HandleAsync(EsputnikAddUpdateContactUserTaskCommand request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _esputnikService.AddUpdateContactAsync(request.ContactId, request.DirectionId, cancellationToken);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
