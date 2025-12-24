using Edenlab.Creatio.Abstractions.SchemaManagers;
using Edenlab.Creatio.EntityFramework.Generation;
using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.Attributes;
using Expertus.Creatio.Data;
using Microsoft.AspNet.Mvc;

namespace Expertus.Creatio.Api.Controllers;

[Route("api/v1/entities/code-gen")]
[ExposesProblemDetails]
public class EntityCodeGenController : ApiControllerBase
{
    private readonly IEntitySchemaManager _entitySchemaManager;
    private readonly IEntityFileService _entityFileService;

    public EntityCodeGenController(
        IEntitySchemaManager entitySchemaManager,
        IEntityFileService entityFileService)
    {
        _entitySchemaManager = entitySchemaManager;
        _entityFileService = entityFileService;
    }

    /// <summary>
    /// Regenerates C# code gen Entities.
    /// </summary>
    /// <param name="entityName">Entity schema to use as root for generation.</param>
    /// <returns>No content.</returns>
    [HttpPost("{entityName}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GenerateFile([FromRoute] string entityName)
    {
        var schema = _entitySchemaManager.GetSchemaByName(entityName);
        _entityFileService.GenerateFile(schema, typeof(IDataAssemblyMarker).Assembly);
        return NoContent();
    }
}
