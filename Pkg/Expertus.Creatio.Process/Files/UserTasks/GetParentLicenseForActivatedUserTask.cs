using Edenlab.Creatio.Process;
using Expertus.Creatio.Core.Features.Licenses.Queries;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks
{
    internal class GetParentLicenseForActivatedUserTaskQuery : IUserTaskRequest<Guid>
    {
        public Guid LicenseId { get; set; }
    }
    internal class GetParentLicenseForActivatedUserTask : IUserTaskRequestHandler<GetParentLicenseForActivatedUserTaskQuery, Guid>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<GetParentLicenseForActivatedUserTask> _logger;

        public GetParentLicenseForActivatedUserTask(IMediator mediator, ILogger<GetParentLicenseForActivatedUserTask> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task<Guid> HandleAsync(GetParentLicenseForActivatedUserTaskQuery request, CancellationToken cancellationToken = default)
        {
            _logger.LogWarning("Start GetParentLicenseForActivatedUserTask, request Id: {@request}", request.LicenseId);
            return await _mediator.Send(new GetParentLicenseForActivatedQuery(request.LicenseId),cancellationToken);
        }
    }
}
