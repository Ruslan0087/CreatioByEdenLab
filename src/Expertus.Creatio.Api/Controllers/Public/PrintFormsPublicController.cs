using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.AspNet.Mvc;
using System;

namespace Expertus.Creatio.Api.Controllers.Public;

[Route("api/public/print-forms")]
public class PrintFormsPublicController : ApiControllerBase
{
    private readonly IPrintFormsService _printFormsService;

    public PrintFormsPublicController(IPrintFormsService printFormsService)
    {
        _printFormsService = printFormsService;
    }

    [HttpGet("{printFormId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Generates a file")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(BaseResponse<object>), Description = "When print form template not found")]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity, Type = typeof(BaseResponse<object>), Description = "When system business logic fails")]
    public async Task<IActionResult> GenerateAsync(
        [FromRoute] Guid printFormId,
        [FromQuery] Guid recordId)
    {
        var generatedFile = await _printFormsService.GenerateAsync(printFormId, recordId);
        var fileName = $"{generatedFile.Caption}.{generatedFile.Format}";
        return File(new FileResponse(fileName, generatedFile.Data));
    }
}
