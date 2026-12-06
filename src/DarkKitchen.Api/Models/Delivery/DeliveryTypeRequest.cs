using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Api.Models.Delivery;

public class DeliveryTypeRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Cost { get; set; }

    public DeliveryType ToDomain() => new DeliveryType
    {
        Name = Name,
        Cost = Cost
    };
}
