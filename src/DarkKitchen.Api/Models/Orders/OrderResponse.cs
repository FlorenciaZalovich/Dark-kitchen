using DarkKitchen.Domain.Entities;
using DomainUser = DarkKitchen.Domain.Entities.User;

namespace DarkKitchen.Api.Models.Orders;

public class OrderResponse
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientSurname { get; set; } = string.Empty;
    public string ClientPhone { get; set; } = string.Empty;
    public int OrderNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string DeliveryType { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal Total { get; set; }
    public AddressResponse Address { get; set; } = new();
    public List<OrderProductResponse> Products { get; set; } = [];

    public static OrderResponse FromDomain(Order order, DomainUser client) => new()
    {
        Id = order.Id,
        ClientId = order.ClientId,
        ClientName = client.Name,
        ClientSurname = client.Surname,
        ClientPhone = client.Phone,
        OrderNumber = order.OrderNumber,
        Status = order.Status.ToString(),
        Date = order.Date,
        DeliveryType = order.DeliveryType.Name,
        Subtotal = order.Subtotal,
        ShippingCost = order.DeliveryType.Cost,
        Total = order.Total,
        Address = AddressResponse.FromDomain(order.Address),
        Products = order.Products.Select(p => OrderProductResponse.FromDomain(p, order.Promotions)).ToList()
    };
}
