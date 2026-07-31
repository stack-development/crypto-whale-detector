using System.Timers;
using CryptoWhale.Domain;

namespace CryptoWhale.Infrastructure;

public class MockPriceProvider : IPriceProvider
{
    private System.Timers.Timer? _timer;
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
    public readonly Random _random = new();
    private bool _isRunning;

    public event Action<PriceTick>? OnPriceReceived;

    public async Task StartAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            if (_timer is null)
            {
                _timer = new System.Timers.Timer(2000);
                _timer.Elapsed += OnTimerElapsed;
                _timer.AutoReset = true;
                _timer.Enabled = true;
                _isRunning = true;
                
                Console.WriteLine("MockPriceProvider started");
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task StopAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            if (!_isRunning) return;

            _timer?.Stop();
            _timer?.Dispose();
            _timer = null;
            _isRunning = false;

            Console.WriteLine("MockPriceProvider stopped.");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
    {
        var price = 50_000m + (decimal)_random.NextDouble() * 20_000m;
        var tick = new PriceTick
        {
            Symbol = "BTCUSDT",
            Price = Math.Round(price, 2),
            CreatedAt = DateTime.UtcNow
        };

        OnPriceReceived?.Invoke(tick);
    }
}
