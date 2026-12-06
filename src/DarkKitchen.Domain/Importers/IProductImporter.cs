using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Domain.Importers;

public interface IProductImporter
{
    string Name { get; }
    IEnumerable<Product> ImportProducts(string source);
}
