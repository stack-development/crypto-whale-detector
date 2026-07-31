namespace CryptoWhale.Domain;

public class PriceTick
{
    public string Symbol { get; set; } = String.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}
