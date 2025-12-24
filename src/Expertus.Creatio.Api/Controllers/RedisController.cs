using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.Attributes;
using Microsoft.AspNet.Mvc;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Expertus.Creatio.Api.Controllers;

[Route("api/v1/redis")]
[ExposesProblemDetails]
public class RedisController : ApiControllerBase
{
    private readonly IConfiguration _configuration;

    public RedisController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Returns a list of stored Redis cache keys.
    /// </summary>
    /// <param name="pattern">Redis key scan pattern.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of Redis cache keys.</returns>
    [HttpGet("keys")]
    public async Task<IActionResult> GetKeys(
        [FromQuery] string? pattern = "*",
        CancellationToken cancellationToken = default)
    {
        var options = new ConfigurationOptions();
        options.ParseCreatio(_configuration.GetConnectionString("redis"));

        using var connection = await ConnectionMultiplexer.ConnectAsync(options);
        var server = connection.GetServer(connection.GetEndPoints().First());

        var result = new List<string>();
        await foreach (var key in server.KeysAsync(options.DefaultDatabase!.Value, pattern)
                           .WithCancellation(cancellationToken))
        {
            result.Add(key);
        }

        return Ok(result);
    }

    /// <summary>
    /// Returns a value of Redis key.
    /// </summary>
    /// <param name="key">Redis cache key.</param>
    /// <returns>Value of Redis key. Response is different of Key type.</returns>
    /// <exception cref="ArgumentOutOfRangeException">When Redis key type is not supported.</exception>
    [HttpGet("keys/{key}")]
    public async Task<IActionResult> GetValue([FromRoute] string key)
    {
        var options = new ConfigurationOptions();
        options.ParseCreatio(_configuration.GetConnectionString("redis"));

        using var connection = await ConnectionMultiplexer.ConnectAsync(options);
        var database = connection.GetDatabase();

        // string, list, set, zset, hash and stream.
        var keyType = await database.KeyTypeAsync(key);

        switch (keyType)
        {
            case RedisType.String:
                var str = await database.StringGetAsync(key);
                return Ok(str);
            case RedisType.List:
                var list = await database.ListRangeAsync(key);

                return Ok(list.Select(x => x.ToString()));
            case RedisType.Set:
                var set = new List<string>();
                await foreach (var setEntry in database.SetScanAsync(key, "*"))
                {
                    set.Add(setEntry);
                }

                return Ok(set);
            case RedisType.SortedSet:
                var sortedSet = new ArrayList();
                await foreach (var sortedSetEntry in database.SortedSetScanAsync(key, "*"))
                {
                    sortedSet.Add(new
                    {
                        score = sortedSetEntry.Score,
                        value = sortedSetEntry.Element.ToString()
                    });
                }

                return Ok(sortedSet);
            case RedisType.Hash:
                var hashSet = await database.HashGetAllAsync(key);

                return Ok(hashSet.Select(x => new
                {
                    hash = x.Name.ToString(),
                    value = x.Value.ToString()
                }));
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    /// <summary>
    /// Flushes Default database keys.
    /// </summary>
    /// <returns>No content.</returns>
    [HttpPost("flush")]
    public async Task<IActionResult> FlushDb()
    {
        var options = new ConfigurationOptions();
        options.ParseCreatio(_configuration.GetConnectionString("redis"));

        using var connection = await ConnectionMultiplexer.ConnectAsync(options);
        var server = connection.GetServer(connection.GetEndPoints().First());

        await server.FlushDatabaseAsync(options.DefaultDatabase!.Value);

        return NoContent();
    }
}
