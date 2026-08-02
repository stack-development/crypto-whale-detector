using System.Collections.Concurrent;
using CryptoWhale.Application;
using CryptoWhale.Domain;
using CryptoWhale.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Service Registration
builder.Services.AddDbContext<PriceDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IPriceService, PriceService>();
builder.Services.AddSingleton<IPricePublisher, PricePublisher>();
builder.Services.AddSingleton<PriceConsumer>();
builder.Services.AddScoped<PriceStorageService>();

var app = builder.Build();

var priceService = app.Services.GetRequiredService<IPriceService>();
var pricePublisher = app.Services.GetRequiredService<IPricePublisher>();
var priceConsumer = app.Services.GetRequiredService<PriceConsumer>();

var recentTicks = new ConcurrentBag<PriceTick>();
var symbols = new List<string> { "BTCUSDT", "ETHUSDT", "SOLUSDT", "NOTUSDT" };
var lastPrices = new ConcurrentDictionary<string, decimal>();

foreach (var symbol in symbols) priceService.AddSymbol(symbol);

priceService.OnPriceReceived += (tick) =>
{
    pricePublisher.Publish(tick);
};

var serviceScopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();

priceConsumer.OnPriceReceived += async (tick) =>
{
    Console.WriteLine($"🐋 {tick.Symbol}: {tick.Price} at {tick.CreatedAt}");

    using var scope = serviceScopeFactory.CreateScope();
    var storageService = scope.ServiceProvider.GetRequiredService<PriceStorageService>();
    await storageService.SavePriceAsync(tick);

    if (lastPrices.TryGetValue(tick.Symbol, out var lastPrice))
    {
        var priceChange = Math.Abs(tick.Price - lastPrice) / lastPrice * 100;

        if (priceChange >= 0.5m) 
        {
            Console.WriteLine($"WHALE DETECTED! {tick.Symbol} changed by {priceChange:F2}%");
        }
    }

    lastPrices[tick.Symbol] = tick.Price;
};

app.MapGet("/api/prices/last", (string? symbol) =>
{
    if (string.IsNullOrEmpty(symbol))
        return Results.BadRequest("Symbol is required");
        
    var price = priceService.GetLastPrice(symbol);
    return price == null 
        ? Results.NotFound($"No data for {symbol}") 
        : Results.Ok(price);
});

app.MapGet("/api/prices/all", () =>
{
    return priceService.GetActiveSymbols()
        .Select(s => new { Symbol = s, Price = priceService.GetLastPrice(s) })
        .Where(x => x.Price != null)
        .ToList();
});

app.Run();