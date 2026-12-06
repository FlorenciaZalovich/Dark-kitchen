using System.Reflection;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Importers;
using DarkKitchen.IBusinessLogic;
using Microsoft.Extensions.DependencyInjection;

namespace DarkKitchen.BusinessLogic.Services;

public class ImporterService : IImporterService
{
    private readonly Dictionary<string, IProductImporter> _importers;
    private readonly IServiceScopeFactory? _scopeFactory;

    public ImporterService(string pluginsFolder, IServiceScopeFactory? scopeFactory = null)
    {
        _importers = [];
        _scopeFactory = scopeFactory;
        LoadPlugins(pluginsFolder);
    }

    public ImporterService(IEnumerable<IProductImporter> importers)
    {
        _importers = importers.ToDictionary(i => i.Name);
    }

    public IEnumerable<IProductImporter> GetImporters()
        => _importers.Values;

    public IEnumerable<Product> ImportProducts(string importerName, string source)
    {
        if(!_importers.TryGetValue(importerName, out var importer))
        {
            throw new KeyNotFoundException($"Importer '{importerName}' not found.");
        }

        return importer.ImportProducts(source);
    }

    public int ImportAndSave(string importerName, Stream fileStream, string userEmail)
    {
        var tempPath = Path.GetTempFileName();
        try
        {
            using(var fs = new FileStream(tempPath, FileMode.Create))
            {
                fileStream.CopyTo(fs);
            }

            var products = ImportProducts(importerName, tempPath).ToList();

            using var scope = _scopeFactory!.CreateScope();
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
            foreach(var product in products)
            {
                productService.Create(product, userEmail);
            }

            return products.Count;
        }
        finally
        {
            if(File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    private void LoadPlugins(string pluginsFolder)
    {
        if(!Directory.Exists(pluginsFolder))
        {
            return;
        }

        foreach(var file in Directory.GetFiles(pluginsFolder, "*.dll"))
        {
            var assembly = Assembly.LoadFrom(file);
            var types = assembly
                .GetTypes()
                .Where(t => typeof(IProductImporter).IsAssignableFrom(t)
                    && !t.IsInterface
                    && !t.IsAbstract);

            foreach(var type in types)
            {
                if(Activator.CreateInstance(type) is IProductImporter importer)
                {
                    _importers[importer.Name] = importer;
                }
            }
        }
    }
}
