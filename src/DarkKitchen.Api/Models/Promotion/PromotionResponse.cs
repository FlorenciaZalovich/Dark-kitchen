namespace DarkKitchen.Api.Models.Promotion;

public class PromotionResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal DiscountPercentage { get; set; }
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public List<ProductInPromotionResponse> Products { get; set; } = [];

    public static PromotionResponse FromDomain(DarkKitchen.Domain.Entities.Promotion promotion) => new()
    {
        Id = promotion.Id,
        Name = promotion.Name,
        DiscountPercentage = promotion.DiscountPercentage,
        DateFrom = promotion.DateFrom,
        DateTo = promotion.DateTo,
        Products = promotion.Products.Select(p => new ProductInPromotionResponse
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name
        }).ToList()
    };
}

public class PromotionProductResponse
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}
