namespace DarkKitchen.Domain.Events;

public interface IPromotionObservable
{
    void Subscribe(IPromotionObserver observer);
    void Unsubscribe(IPromotionObserver observer);
}
