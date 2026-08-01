using System.Text;
using System.Text.Json;
using CryptoWhale.Application;
using CryptoWhale.Domain;
using RabbitMQ.Client;

namespace CryptoWhale.Infrastructure;

public class PricePublisher : IPricePublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private bool _disposed;

    public PricePublisher()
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
    }

    public void Publish(PriceTick tick)
    {
        var json = JsonSerializer.Serialize(tick);
        var body = Encoding.UTF8.GetBytes(json);

        _channel.BasicPublish(exchange: "",
                              routingKey: "prices",
                              basicProperties: null,
                              body: body);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _channel?.Close();
        _connection?.Close();
        _disposed = true;
    }
}