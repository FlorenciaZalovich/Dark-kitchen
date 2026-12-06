namespace DarkKitchen.Api.Models.Promotion;

public class PromotionRequest
{
    public string Name { get; set; } = string.Empty;
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public decimal DiscountPercentage { get; set; }
    public List<int> ProductIds { get; set; } = [];

    public DarkKitchen.Domain.Entities.Promotion ToPromotion() => new DarkKitchen.Domain.Entities.Promotion
    {
        Name = Name,
        DateFrom = DateFrom,
        DateTo = DateTo,
        DiscountPercentage = (int)DiscountPercentage
    };
}
