namespace DarkKitchen.Domain.Events;

public interface IProductObservable
{
    void Subscribe(IProductObserver observer);
    void Unsubscribe(IProductObserver observer);
}
