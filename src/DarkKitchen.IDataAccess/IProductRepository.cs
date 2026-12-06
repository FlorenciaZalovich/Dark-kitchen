using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IDataAccess;
public interface IProductRepository : IDataRepository<Product>
{
    Product? GetByCode(string code);
    IEnumerable<Product> GetFiltered(CommercialLine? commercialLine,
    IEnumerable<Category>? categories, string? name);
    IEnumerable<Product> GetAll(string? name, CommercialLine? commercialLine, List<Category>? categories);
}
