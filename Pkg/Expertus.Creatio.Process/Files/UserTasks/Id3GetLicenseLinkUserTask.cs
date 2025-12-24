using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class Id3GetLicenseLinkUserTaskCommand : IUserTaskRequest<(bool Success, string Error)>
    {
        public Guid LicenseId { get; set; }
    }

    internal class Id3GetLicenseLinkUserTask : IUserTaskRequestHandler<Id3GetLicenseLinkUserTaskCommand, (bool Success, string Error)>
    {
        private readonly IId3Service _id3Service;
        private readonly ILocalizationStorage _localizationStorage;
        private readonly ILogger<Id3GetLicenseLinkUserTask> _logger;

        public Id3GetLicenseLinkUserTask(
            IId3Service id3Service,
            ILocalizationStorage localizationStorage,
            ILogger<Id3GetLicenseLinkUserTask> logger)
        {
            _id3Service = id3Service;
            _localizationStorage = localizationStorage;
            _logger = logger;
        }

        public async Task<(bool Success, string Error)> HandleAsync(
            Id3GetLicenseLinkUserTaskCommand request,
            CancellationToken cancellationToken = new CancellationToken())
        {
            try
            {
                await _id3Service.GetLicenseLinkAsync(request.LicenseId, cancellationToken);

                return (true, null);
            }
            catch (BusinessException be)
            {
                return (false, be.ErrorCode is null ?
                    be.Message :
                    _localizationStorage.Get(be.ErrorCode));
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error occurred while trying to get License link from Id3");
                throw;
            }
        }
    }
}
