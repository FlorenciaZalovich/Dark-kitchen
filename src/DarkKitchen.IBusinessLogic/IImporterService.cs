using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Importers;

namespace DarkKitchen.IBusinessLogic;

public interface IImporterService
{
    IEnumerable<IProductImporter> GetImporters();
    IEnumerable<Product> ImportProducts(string importerName, string source);
    int ImportAndSave(string importerName, Stream fileStream, string userEmail);
}
