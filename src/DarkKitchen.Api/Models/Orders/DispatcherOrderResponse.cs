using DarkKitchen.Domain.Entities;
using DomainUser = DarkKitchen.Domain.Entities.User;

namespace DarkKitchen.Api.Models.Orders;

public class DispatcherOrderResponse
{
    public int Id { get; set; }
    public int OrderNumber { get; set; }
    public int ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientSurname { get; set; } = string.Empty;
    public string ClientEmail { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Total { get; set; }
    public List<DispatcherOrderProductResponse> Products { get; set; } = [];

    public static DispatcherOrderResponse FromDomain(Order order, DomainUser? client) => new DispatcherOrderResponse
    {
        Id = order.Id,
        OrderNumber = order.OrderNumber,
        ClientId = order.ClientId,
        ClientName = client?.Name ?? "Usuario eliminado",
        ClientSurname = client?.Surname ?? string.Empty,
        ClientEmail = client?.Email ?? string.Empty,
        Date = order.Date,
        Status = order.Status.ToString(),
        Total = order.Total,
        Products = order.Products.Select(DispatcherOrderProductResponse.FromDomain).ToList()
    };
}

public class DispatcherOrderProductResponse
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    public static DispatcherOrderProductResponse FromDomain(OrderProduct orderProduct) => new DispatcherOrderProductResponse
    {
        Code = orderProduct.Product.Code,
        Name = orderProduct.Product.Name,
        Quantity = orderProduct.Quantity,
        Price = orderProduct.Product.Price
    };
}
