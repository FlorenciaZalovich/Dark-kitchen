using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Events;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;

namespace DarkKitchen.BusinessLogic.Services;

public class ProductService(
    IProductRepository productRepository,
    AuditLogObserver auditLogObserver) : IProductService, IProductObservable
{
    private readonly IProductRepository _productRepository = productRepository;
    private readonly List<IProductObserver> _observers = [auditLogObserver];

    public void Subscribe(IProductObserver observer)
        => _observers.Add(observer);

    public void Unsubscribe(IProductObserver observer)
        => _observers.Remove(observer);

    public Product Create(Product product, string responsibleUser)
    {
        ValidateProductIsActive(product);
        ValidateProductCodeIsUnique(product.Code);
        var created = _productRepository.Add(product);
        _observers.ForEach(o => o.OnProductCreated(created.Id, responsibleUser));
        return created;
    }

    public Product Update(int id, Product product, string responsibleUser)
    {
        var existing = _productRepository.GetById(id);
        ValidateProductExists(existing);
        product.Id = id;
        var updated = _productRepository.Update(product);
        _observers.ForEach(o => o.OnProductUpdated(id, responsibleUser));
        return updated;
    }

    public IEnumerable<Product> GetAll(string? name, CommercialLine? commercialLine, List<Category>? categories)
        => _productRepository.GetAll(name, commercialLine, categories);

    public void Delete(int id, string responsibleUser)
    {
        ValidateProductExists(_productRepository.GetById(id));
        _observers.ForEach(o => o.OnProductDeleted(id, responsibleUser));
        _productRepository.Delete(id);
    }

    private void ValidateProductIsActive(Product product)
    {
        if(!product.IsActive)
        {
            throw new InvalidOperationException("Product must be active to be created.");
        }
    }

    private void ValidateProductCodeIsUnique(string code)
    {
        var existing = _productRepository.GetByCode(code);
        if(existing != null)
        {
            throw new InvalidOperationException("Product code already exists.");
        }
    }

    private static void ValidateProductExists(Product? product)
    {
        if(product == null)
        {
            throw new KeyNotFoundException("Product not found.");
        }
    }
}
