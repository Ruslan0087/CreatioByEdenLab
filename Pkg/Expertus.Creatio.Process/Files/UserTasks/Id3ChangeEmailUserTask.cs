using Edenlab.Creatio.Process;
using Expertus.Creatio.Abstractions.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class Id3ChangeEmailUserTaskCommand : IUserTaskRequest<(bool Success, string Error)>
    {
        public Guid ContactId { get; set; }
    }

    internal class Id3ChangeEmailUserTask : IUserTaskRequestHandler<Id3ChangeEmailUserTaskCommand, (bool Success, string Error)>
    {
        private readonly IId3Service _id3Service;

        public Id3ChangeEmailUserTask(IId3Service id3Service)
        {
            _id3Service = id3Service;
        }

        public async Task<(bool Success, string Error)> HandleAsync(Id3ChangeEmailUserTaskCommand request, CancellationToken cancellationToken = default)
        {
            try
            {
                await _id3Service.PutContactAsync(request.ContactId, cancellationToken);
                await _id3Service.ChangeContactEmailAsync(request.ContactId, cancellationToken);

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
