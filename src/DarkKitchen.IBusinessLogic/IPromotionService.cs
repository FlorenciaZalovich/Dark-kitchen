using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IBusinessLogic;

public interface IPromotionService
{
    Promotion Create(Promotion promotion, List<int> productIds, string responsibleUser);
    Promotion Update(int id, Promotion promotion, List<int> productIds, string responsibleUser);
    Promotion AddProduct(int promotionId, int productId, string responsibleUser);
    Promotion RemoveProduct(int promotionId, int productId, string responsibleUser);
    IEnumerable<Promotion> GetActive(DateTime? date, CommercialLine? commercialLine, int? productId);
    Promotion GetById(int id);
    void Delete(int id, string responsibleUser);
}
