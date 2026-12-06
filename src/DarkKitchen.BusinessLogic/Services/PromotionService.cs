using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Events;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;

namespace DarkKitchen.BusinessLogic.Services;

public class PromotionService(
    IPromotionRepository promotionRepository,
    IProductRepository productRepository,
    AuditLogObserver auditLogObserver) : IPromotionService, IPromotionObservable
{
    private readonly IPromotionRepository _promotionRepository = promotionRepository;
    private readonly IProductRepository _productRepository = productRepository;
    private readonly List<IPromotionObserver> _observers = [auditLogObserver];

    public void Subscribe(IPromotionObserver observer)
        => _observers.Add(observer);

    public void Unsubscribe(IPromotionObserver observer)
        => _observers.Remove(observer);

    public Promotion Create(Promotion promotion, List<int> productIds, string responsibleUser)
    {
        var products = productIds.Select(_productRepository.GetById).ToList();
        if(products.Any(p => p == null))
        {
            throw new KeyNotFoundException("One or more products not found.");
        }

        promotion.Products = products!;
        ValidateProductsHaveNoActivePromotion(promotion);
        var created = _promotionRepository.Add(promotion);
        _observers.ForEach(o => o.OnPromotionCreated(created.Id, responsibleUser));
        return created;
    }

    public Promotion Update(int id, Promotion promotion, List<int> productIds, string responsibleUser)
    {
        var existing = _promotionRepository.GetById(id);
        ValidatePromotionExists(existing);
        existing!.Name = promotion.Name;
        existing.DateFrom = promotion.DateFrom;
        existing.DateTo = promotion.DateTo;
        existing.DiscountPercentage = promotion.DiscountPercentage;

        var products = productIds.Select(_productRepository.GetById).ToList();
        if(products.Any(p => p == null))
        {
            throw new KeyNotFoundException("One or more products not found.");
        }

        existing.Products = products!;
        ValidateProductsHaveNoActivePromotion(existing);

        var updated = _promotionRepository.Update(existing);
        _observers.ForEach(o => o.OnPromotionUpdated(id, responsibleUser));
        return updated;
    }

    public Promotion AddProduct(int promotionId, int productId, string responsibleUser)
    {
        var promotion = _promotionRepository.GetById(promotionId);
        ValidatePromotionExists(promotion);
        var product = _productRepository.GetById(productId);
        ValidateProductExists(product);
        ValidateProductHasNoActivePromotion(productId);
        var updated = _promotionRepository.AddProduct(promotionId, product!);
        _observers.ForEach(o => o.OnPromotionUpdated(promotionId, responsibleUser));
        return updated;
    }

    public Promotion RemoveProduct(int promotionId, int productId, string responsibleUser)
    {
        var promotion = _promotionRepository.GetById(promotionId);
        ValidatePromotionExists(promotion);
        var product = _productRepository.GetById(productId);
        ValidateProductExists(product);
        var updated = _promotionRepository.RemoveProduct(promotionId, product!);
        _observers.ForEach(o => o.OnPromotionUpdated(promotionId, responsibleUser));
        return updated;
    }

    public IEnumerable<Promotion> GetActive(DateTime? date, CommercialLine? commercialLine, int? productId)
    {
        if(date == null)
        {
            throw new ArgumentException("date is required.");
        }

        return _promotionRepository.GetActive(date.Value, commercialLine, productId);
    }

    public Promotion GetById(int id)
    {
        var promotion = _promotionRepository.GetById(id);
        ValidatePromotionExists(promotion);
        return promotion!;
    }

    public void Delete(int id, string responsibleUser)
    {
        var promotion = _promotionRepository.GetById(id);
        ValidatePromotionExists(promotion);
        _observers.ForEach(o => o.OnPromotionDeleted(id, responsibleUser));
        _promotionRepository.Delete(id);
    }

    private void ValidateProductsHaveNoActivePromotion(Promotion promotion)
    {
        var productIds = promotion.Products.Select(p => p.Id);
        var activePromotions = _promotionRepository.GetActiveForProducts(DateTime.Now, productIds);
        if(activePromotions.Any())
        {
            throw new InvalidOperationException("Product already has an active promotion.");
        }
    }

    private static void ValidatePromotionExists(Promotion? promotion)
    {
        if(promotion == null)
        {
            throw new KeyNotFoundException("Promotion not found.");
        }
    }

    private static void ValidateProductExists(Product? product)
    {
        if(product == null)
        {
            throw new KeyNotFoundException("Product not found.");
        }
    }

    private void ValidateProductHasNoActivePromotion(int productId)
    {
        var activePromotions = _promotionRepository.GetActiveForProducts(DateTime.Now, [productId]);
        if(activePromotions.Any())
        {
            throw new InvalidOperationException("Product already has an active promotion.");
        }
    }
}
