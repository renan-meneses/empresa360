using System.Text;
using System.Text.Json;
using Empresa360.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace Empresa360.Infra.Messaging.Services;

public class MessageBusService : IMessageBus
{
    private readonly IConfiguration _configuration;

    public MessageBusService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task PublishAsync<T>(string queue, T message, CancellationToken cancellationToken = default)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:Host"] ?? "localhost",
            UserName = _configuration["RabbitMQ:User"] ?? "guest",
            Password = _configuration["RabbitMQ:Password"] ?? "guest"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(queue, durable: true, exclusive: false, autoDelete: false);

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        channel.BasicPublish(exchange: "", routingKey: queue, body: body);

        return Task.CompletedTask;
    }

    public Task SubscribeAsync<T>(string queue, Func<T, Task> handler, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Consumer deve ser implementado como BackgroundService.");
    }
}
