namespace CryptoWhale.Domain;

public class PriceTick
{
    public int Id { get; set; }
    public string Symbol { get; set; } = String.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}
