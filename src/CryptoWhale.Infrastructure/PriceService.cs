using System.Collections.Concurrent;
using CryptoWhale.Application;
using CryptoWhale.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace CryptoWhale.Infrastructure;

public class PriceService : IPriceService
{
    private readonly ConcurrentDictionary<string, PriceTick> _lastPrices = new();
    private readonly ConcurrentDictionary<string, IPriceProvider> _providers = new();
    private readonly IServiceProvider _serviceProvider;

    public event Action<PriceTick>? OnPriceReceived;

    public PriceService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void AddSymbol(string symbol)
    {
        if (_providers.ContainsKey(symbol)) return;

        var provider = ActivatorUtilities.CreateInstance<BinancePriceProvider>(_serviceProvider, symbol);
        
        provider.OnPriceReceived += tick =>
        {
            _lastPrices[tick.Symbol] = tick;
            OnPriceReceived?.Invoke(tick);
        };

        provider.StartAsync().Wait();

        _providers[symbol] = provider;
        Console.WriteLine($"Added symbol: {symbol}");
    }

    public void RemoveSymbol(string symbol)
    {
        if (_providers.TryRemove(symbol, out var provider))
        {
            provider.StopAsync().Wait();
            Console.WriteLine($"Removed symbol: {symbol}");
        }
    }

    public PriceTick? GetLastPrice(string symbol)
    {
        _lastPrices.TryGetValue(symbol, out var tick);
        return tick;
    }

    public IEnumerable<string> GetActiveSymbols()
    {
        return _providers.Keys;
    }
}