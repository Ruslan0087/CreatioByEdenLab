using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class Id3PutContactUserTaskCommand : IUserTaskRequest<(bool Success, string Error)>
    {
        public Guid ContactId { get; set; }
    }

    internal class Id3PutContactUserTask : IUserTaskRequestHandler<Id3PutContactUserTaskCommand, (bool Success, string Error)>
    {
        private readonly IId3Service _id3Service;
        private readonly ILogger<Id3PutContactUserTask> _logger;

        public Id3PutContactUserTask(
            IId3Service id3Service,
            ILogger<Id3PutContactUserTask> logger)
        {
            _id3Service = id3Service;
            _logger = logger;
        }

        public async Task<(bool Success, string Error)> HandleAsync(Id3PutContactUserTaskCommand request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _id3Service.PutContactAsync(request.ContactId, cancellationToken);
                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errors occurred while trying to create contact in Id3");
                return (false, ex.Message);
            }
        }
    }
}
