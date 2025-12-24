using Edenlab.Creatio.Process;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks.Class
{
    internal abstract class RequestHandlerResponseWrapper<TResponse>
    {
        public abstract Task<TResponse> HandleAsync(IUserTaskRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken = default(CancellationToken));
    }
}
