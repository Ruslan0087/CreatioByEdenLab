using Edenlab.Creatio.Abstractions.Exceptions;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System;

namespace Expertus.Creatio.Infrastructure.RabbitMQ;

public class RabbitMQService : IRabbitMQService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMQService> _logger;

    public RabbitMQService(
        IConfiguration configuration,
        ILogger<RabbitMQService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public int PurgeQueue(string queueName)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(_configuration.GetConnectionString("messageBroker"))
        };
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();
        var purgedMessages = channel.QueuePurge(queueName);
        _logger.LogInformation("Queue {@QueueName} purged", queueName);
        return (int)purgedMessages;
    }

    public void DeleteQueue(string queue)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(_configuration.GetConnectionString("messageBroker"))
        };
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        var messageCount = channel.MessageCount(queue);
        if (messageCount > 0)
        {
            throw new BusinessException("Unable to delete not empty queue.");
        }

        _logger.LogWarning("Deleting {Queue} from RabbitMQ", queue);
        channel.QueueDelete(queue);
    }

    public void DeleteExchange(string exchange)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(_configuration.GetConnectionString("messageBroker"))
        };
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        _logger.LogWarning("Deleting {Exchange} from RabbitMQ", exchange);
        channel.ExchangeDelete(exchange);
    }

    public int GetMessageCountByQueue(string queueName)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(_configuration.GetConnectionString("messageBroker"))
        };
        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();
        try
        {
            var messagesCount = channel.MessageCount(queueName);
            _logger.LogInformation("Queue {@QueueName} has {@MessagesCount} messages", queueName, messagesCount);
            return (int)messagesCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Queue {@QueueName} not found. with error", queueName);
            throw;
        }
    }
}
