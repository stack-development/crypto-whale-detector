using CryptoWhale.Domain;

namespace CryptoWhale.Application;

public interface IPricePublisher
{
    void Publish(PriceTick tick);
}