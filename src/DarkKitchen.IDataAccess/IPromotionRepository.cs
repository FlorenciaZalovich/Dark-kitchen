using DarkKitchen.Domain.Entities;
namespace DarkKitchen.IDataAccess;
public interface IPromotionRepository : IDataRepository<Promotion>
{
    new void Delete(int id);
    IEnumerable<Promotion> GetActive(DateTime date, CommercialLine? commercialLine, int? productId);
    IEnumerable<Promotion> GetActiveForProducts(DateTime date, IEnumerable<int> productIds);
    Promotion AddProduct(int promotionId, Product product);
    Promotion RemoveProduct(int promotionId, Product product);
}
