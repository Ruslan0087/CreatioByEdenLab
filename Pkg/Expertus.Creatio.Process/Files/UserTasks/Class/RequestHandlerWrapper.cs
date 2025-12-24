using Edenlab.Creatio.Process;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Process.UserTasks.Class
{
    internal class RequestHandlerWrapper<TRequest, TResponse> : RequestHandlerResponseWrapper<TResponse> where TRequest : IUserTaskRequest<TResponse>
    {
        public override Task<TResponse> HandleAsync(IUserTaskRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken = default(CancellationToken))
        {
            return serviceProvider.GetRequiredService<IUserTaskRequestHandler<TRequest, TResponse>>().HandleAsync((TRequest)request, cancellationToken);
        }
    }
}
