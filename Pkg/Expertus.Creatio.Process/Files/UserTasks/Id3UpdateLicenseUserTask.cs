using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class Id3UpdateLicenseUserTaskCommand : IUserTaskRequest<(bool Success, string Error)>
    {
        public Guid LicenseId { get; set; }
    }

    internal class Id3UpdateLicenseUserTask : IUserTaskRequestHandler<Id3UpdateLicenseUserTaskCommand, (bool Success, string Error)>
    {
        private readonly IId3Service _id3Service;
        private readonly ILogger<Id3UpdateLicenseUserTask> _logger;

        public Id3UpdateLicenseUserTask(
            IId3Service id3Service,
            ILogger<Id3UpdateLicenseUserTask> logger)
        {
            _id3Service = id3Service;
            _logger = logger;
        }

        public async Task<(bool Success, string Error)> HandleAsync(Id3UpdateLicenseUserTaskCommand request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _id3Service.UpdateLicenseAsync(request.LicenseId, cancellationToken);

                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Errors occurred while trying to update license in Id3");
                return (false, ex.Message);
            }
        }
    }
}
