using System.Text;
using System.Text.Json;
using CryptoWhale.Application;
using CryptoWhale.Domain;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CryptoWhale.Infrastructure;

public class PriceConsumer : IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private bool _disposed;

    public event Action<PriceTick>? OnPriceReceived;

    public PriceConsumer()
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            UserName = "guest",
            Password = "guest"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.QueueDeclare(queue: "prices",
                              durable: false,
                              exclusive: false,
                              autoDelete: false,
                              arguments: null);

        var consumer = new EventingBasicConsumer(_channel);
        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var tick = JsonSerializer.Deserialize<PriceTick>(message);

            if (tick != null)
            {
                OnPriceReceived?.Invoke(tick);
            }
        };

        _channel.BasicConsume(queue: "prices",
                              autoAck: true,
                              consumer: consumer);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _channel?.Close();
        _connection?.Close();
        _disposed = true;
    }
}