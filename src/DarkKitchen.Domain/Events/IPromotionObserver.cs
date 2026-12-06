namespace DarkKitchen.Domain.Events;

public interface IPromotionObserver
{
    void OnPromotionCreated(int promotionId, string responsibleUser);
    void OnPromotionUpdated(int promotionId, string responsibleUser);
    void OnPromotionDeleted(int promotionId, string responsibleUser);
}
