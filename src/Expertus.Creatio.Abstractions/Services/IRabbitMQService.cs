namespace Expertus.Creatio.Abstractions.Services;

public interface IRabbitMQService
{
    public int GetMessageCountByQueue(string queueName);
    public int PurgeQueue(string queueName);
    public void DeleteQueue(string queue);
    public void DeleteExchange(string exchange);
}
