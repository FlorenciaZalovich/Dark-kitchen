using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess;

public class PromotionRepository(DarkKitchenContext context) : IPromotionRepository
{
    private readonly DarkKitchenContext _context = context;

    public Promotion Add(Promotion promotion)
    {
        _context.Promotions.Add(promotion);
        _context.SaveChanges();
        return promotion;
    }

    public Promotion? GetById(int id)
        => _context.Promotions
            .AsNoTracking()
            .Include(p => p.Products)
            .FirstOrDefault(p => p.Id == id);

    public IEnumerable<Promotion> GetAll()
        => _context.Promotions
            .Include(p => p.Products)
            .ToList();

    public Promotion Update(Promotion promotion)
    {
        var existing = _context.Promotions
            .Include(p => p.Products)
            .FirstOrDefault(p => p.Id == promotion.Id);
        if(existing == null)
        {
            return promotion;
        }

        existing.Name = promotion.Name;
        existing.DateFrom = promotion.DateFrom;
        existing.DateTo = promotion.DateTo;
        existing.DiscountPercentage = promotion.DiscountPercentage;
        existing.Products = promotion.Products;
        _context.SaveChanges();
        return existing;
    }

    public Promotion AddProduct(int promotionId, Product product)
    {
        var existing = _context.Promotions
            .Include(p => p.Products)
            .FirstOrDefault(p => p.Id == promotionId);
        if(existing == null)
        {
            throw new KeyNotFoundException("Promotion not found.");
        }

        existing.Products.Add(product);
        _context.SaveChanges();
        return existing;
    }

    public Promotion RemoveProduct(int promotionId, Product product)
    {
        var existing = _context.Promotions
            .Include(p => p.Products)
            .FirstOrDefault(p => p.Id == promotionId) ?? throw new KeyNotFoundException("Promotion not found.");
        var toRemove = existing.Products.FirstOrDefault(p => p.Id == product.Id);
        if(toRemove != null)
        {
            existing.Products.Remove(toRemove);
        }

        _context.SaveChanges();
        return existing;
    }

    public void Delete(int id)
    {
        var promotion = _context.Promotions.Find(id);
        if(promotion != null)
        {
            _context.Promotions.Remove(promotion);
            _context.SaveChanges();
        }
    }

    public bool Exists(int id)
        => _context.Promotions.Any(p => p.Id == id);

    public IEnumerable<Promotion> GetActive(DateTime date,
        CommercialLine? commercialLine, int? productId)
    {
        var query = _context.Promotions
            .Include(p => p.Products)
            .Where(p => p.DateFrom <= date && p.DateTo >= date);
        if(commercialLine.HasValue)
        {
            query = query.Where(p =>
                p.Products.Any(prod => prod.CommercialLine == commercialLine.Value));
        }

        if(productId.HasValue)
        {
            query = query.Where(p =>
                p.Products.Any(prod => prod.Id == productId.Value));
        }

        return query.ToList();
    }

    public IEnumerable<Promotion> GetActiveForProducts(DateTime date,
        IEnumerable<int> productIds)
        => _context.Promotions
            .Include(p => p.Products)
            .Where(p => p.DateFrom <= date && p.DateTo >= date
                && p.Products.Any(prod => productIds.Contains(prod.Id)))
            .ToList();
}
