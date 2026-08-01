using CryptoWhale.Domain;

namespace CryptoWhale.Infrastructure;

public class PriceStorageService
{
    private readonly PriceDbContext _context;

    public PriceStorageService(PriceDbContext context)
    {
        _context = context;
    }

    public async Task SavePriceAsync(PriceTick tick)
    {
        await _context.PriceTicks.AddAsync(tick);
        await _context.SaveChangesAsync();
    }
}