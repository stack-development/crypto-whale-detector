using CryptoWhale.Application;
using CryptoWhale.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрируем сервисы
builder.Services.AddDbContext<PriceDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IPriceService, PriceService>();
builder.Services.AddSingleton<IPricePublisher, PricePublisher>();
builder.Services.AddSingleton<PriceConsumer>();
builder.Services.AddScoped<PriceStorageService>(); // Scoped, а не Singleton

var app = builder.Build();

var priceService = app.Services.GetRequiredService<IPriceService>();
var pricePublisher = app.Services.GetRequiredService<IPricePublisher>();
var priceConsumer = app.Services.GetRequiredService<PriceConsumer>();

priceService.OnPriceReceived += (tick) =>
{
    pricePublisher.Publish(tick);
};

// Получаем фабрику для создания скоупов
var serviceScopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();

priceConsumer.OnPriceReceived += async (tick) =>
{
    Console.WriteLine($"🐋 {tick.Symbol}: {tick.Price} at {tick.CreatedAt}");

    // Создаём новый скоуп для каждого сообщения
    using var scope = serviceScopeFactory.CreateScope();
    var storageService = scope.ServiceProvider.GetRequiredService<PriceStorageService>();
    await storageService.SavePriceAsync(tick);
};

priceService.AddSymbol("BTCUSDT");
priceService.AddSymbol("ETHUSDT");
priceService.AddSymbol("SOLUSDT");
priceService.AddSymbol("NOTUSDT");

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