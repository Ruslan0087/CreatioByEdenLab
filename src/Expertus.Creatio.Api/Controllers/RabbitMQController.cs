using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.Attributes;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.AspNet.Mvc;

namespace Expertus.Creatio.Api.Controllers;

[Route("api/rabbitmq")]
[ExposesProblemDetails]
public class RabbitMqController : ApiControllerBase
{
    private readonly IRabbitMQService _rabbitMqService;

    public RabbitMqController(IRabbitMQService rabbitMqService)
    {
        _rabbitMqService = rabbitMqService;
    }

    /// <summary>
    /// Purges all messages from a specified queue.
    /// </summary>
    /// <param name="queue">Name of a queue to purge.</param>
    /// <returns>Count of purged messages.</returns>
    [HttpGet("queues/{queue}/purge")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult PurgeQueue([FromRoute] string queue)
    {
        var purgedMessages = _rabbitMqService.PurgeQueue(queue);
        return Ok(new
        {
            purged = true,
            purgedMessages
        });
    }

    /// <summary>
    /// Returns a message count in a specified queue.
    /// </summary>
    /// <param name="queue">Name of a queue to count the messages.</param>
    /// <returns>Queue messages count.</returns>
    [HttpGet("queues/{queue}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetQueueMessageCount([FromRoute] string queue)
    {
        var messagesCount = _rabbitMqService.GetMessageCountByQueue(queue);
        return Ok(new
        {
            queue,
            messagesCount
        });
    }

    /// <summary>
    /// Deletes a queue from RabbitMQ.
    /// </summary>
    /// <param name="queue">Name of a queue to delete.</param>
    /// <returns>No content.</returns>
    [HttpDelete("queues/{queue}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult DeleteQueue([FromRoute] string queue)
    {
        _rabbitMqService.DeleteQueue(queue);
        return NoContent();
    }

    /// <summary>
    /// Deletes an exchange from RabbitMQ.
    /// </summary>
    /// <param name="exchange">Name of exchange to delete.</param>
    /// <returns>No content.</returns>
    [HttpDelete("exchanges/{exchange}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult DeleteExchange([FromRoute] string exchange)
    {
        _rabbitMqService.DeleteExchange(exchange);
        return NoContent();
    }
}
