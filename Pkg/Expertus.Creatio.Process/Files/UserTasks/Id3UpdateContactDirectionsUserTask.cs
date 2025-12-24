using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class Id3UpdateContactDirectionsUserTaskCommand : IUserTaskRequest<(bool Success, string Error)>
    {
        public Guid ContactId { get; set; }
    }

    internal class Id3UpdateContactDirectionsUserTask : IUserTaskRequestHandler<Id3UpdateContactDirectionsUserTaskCommand, (bool Success, string Error)>
    {
        private readonly IId3Service _id3Service;

        public Id3UpdateContactDirectionsUserTask(IId3Service id3Service)
        {
            _id3Service = id3Service;
        }

        public async Task<(bool Success, string Error)> HandleAsync(Id3UpdateContactDirectionsUserTaskCommand request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _id3Service.UpdateContactDirectionsAsync(request.ContactId, cancellationToken);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
