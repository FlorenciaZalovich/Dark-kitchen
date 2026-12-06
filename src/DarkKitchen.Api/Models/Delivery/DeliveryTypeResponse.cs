using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Api.Models.Delivery;

public class DeliveryTypeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Cost { get; set; }

    public static DeliveryTypeResponse FromDomain(DeliveryType deliveryType) => new()
    {
        Id = deliveryType.Id,
        Name = deliveryType.Name,
        Cost = deliveryType.Cost
    };
}
