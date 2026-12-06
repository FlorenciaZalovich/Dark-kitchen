using DarkKitchen.Domain.Entities;
namespace DarkKitchen.Api.Models.Orders;
public class CreateOrderResponse
{
    public int ClientId { get; set; }
    public int OrderNumber { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal DiscountApplied { get; set; }
    public decimal Total { get; set; }
    public static CreateOrderResponse FromDomain(Order order) => new()
    {
        ClientId = order.ClientId,
        OrderNumber = order.OrderNumber,
        Subtotal = order.Subtotal,
        ShippingCost = order.DeliveryType.Cost,
        DiscountApplied = order.Subtotal - order.CalculateSubtotalWithPromotions(),
        Total = order.Total
    };
}
