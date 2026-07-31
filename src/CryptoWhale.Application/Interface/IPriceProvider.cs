using CryptoWhale.Domain;

public interface IPriceProvider
{
    Task StartAsync();
    Task StopAsync();
    event Action<PriceTick> OnPriceReceived;
}