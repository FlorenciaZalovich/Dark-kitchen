namespace DarkKitchen.Domain.Events;

public interface IProductObserver
{
    void OnProductCreated(int productId, string responsibleUser);
    void OnProductUpdated(int productId, string responsibleUser);
    void OnProductDeleted(int productId, string responsibleUser);
}
