using System.Timers;
using Binance.Net.Clients;
using Binance.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoWhale.Domain;

namespace CryptoWhale.Infrastructure;

public class BinancePriceProvider : IPriceProvider, IDisposable
{
    private readonly string _symbol;
    private readonly BinanceSocketClient _socketClient;
    private bool _disposed;

    private UpdateSubscription? _subscription;

    public event Action<PriceTick>? OnPriceReceived;

    public BinancePriceProvider(string symbol)
    {
        _symbol = symbol;
        _socketClient = new BinanceSocketClient();
    }

    public async Task StartAsync()
    {
        Console.WriteLine($"Connecting to Websocket for {_symbol}...");

        var subscriptionResult = await _socketClient.SpotApi.ExchangeData.SubscribeToTickerUpdatesAsync(_symbol, data =>
        {
            var tick = data.Data;
            var priceTick = new PriceTick
            {
                Symbol = _symbol,
                Price = tick.LastPrice,
                CreatedAt = DateTime.UtcNow
            };

            OnPriceReceived?.Invoke(priceTick);
        });

        if (subscriptionResult.Success)
        {
            _subscription = subscriptionResult.Data;
            Console.WriteLine($"Websocket connected! {_symbol}");
        }
        else
        {
            Console.WriteLine($"Error connect to WebSocket {_symbol}: {subscriptionResult.Error}");
        }
    }

    public async Task StopAsync()
    {
        if (_subscription != null)
        {
            await _subscription.CloseAsync(); 
            Console.WriteLine($"WebSocket disabled for {_symbol}");
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _socketClient?.Dispose();
        _disposed = true;
    }
}