using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess;

public class ProductRepository(DarkKitchenContext context) : IProductRepository
{
    private readonly DarkKitchenContext _context = context;

    public Product Add(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
        return product;
    }

    public Product? GetById(int id)
    => _context.Products.FirstOrDefault(p => p.Id == id);

    public IEnumerable<Product> GetAll()
        => _context.Products.ToList();

    public Product Update(Product product)
    {
        var existing = _context.Products.Find(product.Id);
        if(existing == null)
        {
            return product;
        }

        existing.Code = product.Code;
        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.CommercialLine = product.CommercialLine;
        existing.Category = product.Category;
        existing.Photos = product.Photos;
        existing.Price = product.Price;
        existing.IsActive = product.IsActive;
        _context.SaveChanges();
        return existing;
    }

    public void Delete(int id)
    {
        var product = GetById(id);
        if(product != null)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }
    }

    public bool Exists(int id)
        => _context.Products.Any(p => p.Id == id);

    public Product? GetByCode(string code)
        => _context.Products.FirstOrDefault(p => p.Code == code);

    public IEnumerable<Product> GetFiltered(CommercialLine? commercialLine,
        IEnumerable<Category>? categories, string? name)
    {
        var query = _context.Products.AsQueryable();

        if(commercialLine.HasValue)
        {
            query = query.Where(p => p.CommercialLine == commercialLine.Value);
        }

        if(categories != null && categories.Any())
        {
            query = query.Where(p => categories.Contains(p.Category));
        }

        if(!string.IsNullOrEmpty(name))
        {
            query = query.Where(p => p.Name.Contains(name));
        }

        return query.ToList();
    }

    public IEnumerable<Product> GetAll(string? name, CommercialLine? commercialLine,
        List<Category>? categories)
        => GetFiltered(commercialLine, categories, name);
}
