using System.Timers;
using Binance.Net.Clients;
using CryptoWhale.Domain;

namespace CryptoWhale.Infrastructure;

public class BinancePriceProvider : IPriceProvider, IDisposable
{
    private readonly string _symbol;
    private readonly BinanceRestClient _restClient;
    private System.Timers.Timer? _timer;
    private bool _disposed;

    public event Action<PriceTick>? OnPriceReceived;

    public BinancePriceProvider(string symbol)
    {
        _symbol = symbol;
        _restClient = new BinanceRestClient();
    }

    public async Task StartAsync()
    {
        if (_timer != null) return;

        _timer = new System.Timers.Timer(2000);
        _timer.Elapsed += OnTimerElapsed;
        _timer.AutoReset = true;
        _timer.Enabled = true;

        Console.WriteLine($"BinancePriceProvider started for {_symbol}");

        await FetchPrice();
    }

    public async Task StopAsync()
    {
        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;

        Console.WriteLine($"BinancePriceProvider stopped for {_symbol}");
    }

    private async void OnTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        await FetchPrice();
    }

    private async Task FetchPrice()
    {
        try
        {
            var result = await _restClient.SpotApi.ExchangeData.GetTickerAsync(_symbol);
            
            if (result.Success && result.Data != null)
            {
                var tick = new PriceTick
                {
                    Symbol = _symbol,
                    Price = result.Data.LastPrice,
                    CreatedAt = DateTime.UtcNow,
                };

                OnPriceReceived?.Invoke(tick);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching price for {_symbol}: {ex}");
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _timer?.Dispose();
        _restClient?.Dispose();
        _disposed = true;        
    }

}