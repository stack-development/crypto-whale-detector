using Microsoft.EntityFrameworkCore;
using CryptoWhale.Domain;

namespace CryptoWhale.Infrastructure;

public class PriceDbContext : DbContext
{
    public PriceDbContext(DbContextOptions<PriceDbContext> options) : base(options) { }

    public DbSet<PriceTick> PriceTicks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PriceTick>()
            .HasKey(p => p.Id);

        modelBuilder.Entity<PriceTick>()
            .Property(p => p.Price)
            .HasPrecision(18, 8);

        modelBuilder.Entity<PriceTick>()
            .HasIndex(p => p.CreatedAt);

        modelBuilder.Entity<PriceTick>()
            .HasIndex(p => p.Symbol);
    }
}