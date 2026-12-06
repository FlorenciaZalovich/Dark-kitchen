using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Api.Models.Products;

public class ProductResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CommercialLine { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public List<string> Photos { get; set; } = [];
    public bool IsActive { get; set; }

    public static ProductResponse FromDomain(Product product) => new()
    {
        Id = product.Id,
        Code = product.Code,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        CommercialLine = product.CommercialLine.ToString(),
        Category = product.Category.ToString(),
        Photos = product.Photos,
        IsActive = product.IsActive
    };
}
