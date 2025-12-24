using Common.Logging;
using Edenlab.Creatio.Abstractions;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Edenlab.Creatio.Process;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Threading;
using Terrasoft.Core;
using Terrasoft.Core.Factories;
using Creatio.FeatureToggling;

namespace Expertus.Creatio.Process.UserTasks
{
    public class ExpertusUserTaskMediator
    {
        private readonly UserConnection _userConnection;
        
        private static readonly ConcurrentDictionary<Type, object> RequestHandlers = new ConcurrentDictionary<Type, object>();

        public ExpertusUserTaskMediator(UserConnection userConnection)
        {
            _userConnection = userConnection;
        }

        public TResponse Send<TResponse>(IUserTaskRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            var isAsyncPumpEnabled = Features.GetIsEnabled("EdlAsyncPumpEnabled");
            LogManager.GetLogger("ExpertusUserTaskMediator").Info($"AsyncPumpEnabled {isAsyncPumpEnabled}");
            if (isAsyncPumpEnabled)
            {
                return AsyncPump.Run(
                    async () =>
                    {
                        var rootProvider = ClassFactory.Get<IRootServiceProvider>();
                        using (var scope = rootProvider.CreateScopeWithUserConnection(_userConnection))
                        {
                            var requestType = request.GetType();
                            var handler = (RequestHandlerResponseWrapper<TResponse>)RequestHandlers.GetOrAdd(
                                requestType, CreateHandlerInstance<TResponse>);
                            return await handler.HandleAsync(request, scope.ServiceProvider, cancellationToken);
                        }
                    });
            }

            return new UserTaskMediator(_userConnection).Send(request, cancellationToken);
        }

        private static object CreateHandlerInstance<TResponse>(Type requestType)
        {
            var wrapperType = typeof(RequestHandlerWrapper<,>)
                .MakeGenericType(requestType, typeof(TResponse));

            return Activator.CreateInstance(wrapperType);
        }
    }
    
    internal class RequestHandlerWrapper<TRequest, TResponse> : RequestHandlerResponseWrapper<TResponse>
        where TRequest : IUserTaskRequest<TResponse>
    {
        public override Task<TResponse> HandleAsync(
            IUserTaskRequest<TResponse> request,
            IServiceProvider serviceProvider,
            CancellationToken cancellationToken = default)
        {
            var handler = serviceProvider.GetRequiredService<IUserTaskRequestHandler<TRequest, TResponse>>();
            return handler.HandleAsync((TRequest)request, cancellationToken);
        }
    }
    
    internal abstract class RequestHandlerResponseWrapper<TResponse>
    {
        public abstract Task<TResponse> HandleAsync(IUserTaskRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken = default(CancellationToken));
    }
}
