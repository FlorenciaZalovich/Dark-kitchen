using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Api.Models.Products;

public class ProductRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CommercialLine CommercialLine { get; set; }
    public Category Category { get; set; }
    public List<string> Photos { get; set; } = [];
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public Product ToDomain() => new Product
    {
        Code = Code,
        Name = Name,
        Description = Description,
        CommercialLine = CommercialLine,
        Category = Category,
        Photos = Photos,
        Price = Price,
        IsActive = IsActive
    };
}
