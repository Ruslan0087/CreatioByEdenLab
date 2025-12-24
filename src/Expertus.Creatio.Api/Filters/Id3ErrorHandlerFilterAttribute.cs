using Edenlab.Creatio.Web.AspNet.Extensions;
using Expertus.Creatio.Data.Integrations.Id3;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using Id3Response = Expertus.Creatio.Contracts.Public.Id3.Id3Response;

namespace Expertus.Creatio.Api.Filters;

public class Id3ErrorHandlerFilterAttribute : ActionFilterAttribute
{
    public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
    {
        if (actionExecutedContext.Exception is null)
        {
            return;
        }

        var logger = actionExecutedContext.ActionContext.GetService<ILoggerFactory>()!.CreateLogger("Error");
        logger.LogError(
            actionExecutedContext.Exception,
            "Id3 api call faulted {Url} with {StatusCode}",
            actionExecutedContext.Request.RequestUri.AbsolutePath,
            HttpStatusCode.InternalServerError);
        actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(
            HttpStatusCode.InternalServerError, new Id3Response
            {
                Success = false,
                Error = actionExecutedContext.Exception.Message,
                ErrorCode = Id3Constants.ErrorCodes.ServerError
            });

        actionExecutedContext.Exception = null;
    }
}
