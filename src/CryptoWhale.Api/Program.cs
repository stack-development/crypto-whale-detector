using CryptoWhale.Application;
using CryptoWhale.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IPriceService, PriceService>();

var app = builder.Build();

var priceService = app.Services.GetRequiredService<IPriceService>();
priceService.AddSymbol("BTCUSDT");
priceService.AddSymbol("ETHUSDT");
priceService.AddSymbol("SOLUSDT");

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