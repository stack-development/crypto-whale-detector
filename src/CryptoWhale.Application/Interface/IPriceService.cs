using CryptoWhale.Domain;

namespace CryptoWhale.Application;

public interface IPriceService
{
    event Action<PriceTick> OnPriceReceived;
    void AddSymbol(string symbol);
    void RemoveSymbol(string symbol);
    PriceTick? GetLastPrice(string symbol);
    IEnumerable<string> GetActiveSymbols();
}