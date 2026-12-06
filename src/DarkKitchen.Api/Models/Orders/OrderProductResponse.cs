using DarkKitchen.Domain.Entities;
using DomainPromotion = DarkKitchen.Domain.Entities.Promotion;

namespace DarkKitchen.Api.Models.Orders;
public class OrderProductResponse
{
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string? PromotionApplied { get; set; }
    public decimal? DiscountPercentage { get; set; }

    public static OrderProductResponse FromDomain(OrderProduct orderProduct, List<DomainPromotion> promotions) => new()
    {
        ProductName = orderProduct.Product.Name,
        Quantity = orderProduct.Quantity,
        Price = orderProduct.Product.Price,
        PromotionApplied = promotions
            .Where(p => p.Products.Any(pr => pr.Id == orderProduct.Product.Id))
            .OrderByDescending(p => p.DiscountPercentage)
            .FirstOrDefault()?.Name,
        DiscountPercentage = promotions
            .Where(p => p.Products.Any(pr => pr.Id == orderProduct.Product.Id))
            .OrderByDescending(p => p.DiscountPercentage)
            .FirstOrDefault()?.DiscountPercentage
    };
}
