using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IBusinessLogic;

public interface IProductService
{
    Product Create(Product product, string responsibleUser);
    Product Update(int id, Product product, string responsibleUser);
    IEnumerable<Product> GetAll(string? name, CommercialLine? commercialLine, List<Category>? categories);
    void Delete(int id, string responsibleUser);
}
