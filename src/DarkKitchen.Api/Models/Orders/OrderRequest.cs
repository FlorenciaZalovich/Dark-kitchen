using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Api.Models.Orders;

public class OrderRequest
{
    public int ClientId { get; set; }
    public List<OrderProductRequest> Products { get; set; } = [];
    public int DeliveryTypeId { get; set; }
    public AddressRequest Address { get; set; } = new();

    public Order ToDomain() => new Order
    {
        ClientId = ClientId,
        Products = Products.Select(p => new OrderProduct
        {
            Product = new Product { Id = p.ProductId },
            Quantity = p.Quantity
        }).ToList(),
        DeliveryTypeId = DeliveryTypeId,
        Address = new Address
        {
            Street = Address.Street,
            DoorNumber = Address.DoorNumber,
            Apartment = Address.Apartment
        }
    };
}

public class OrderProductRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class AddressRequest
{
    public string Street { get; set; } = string.Empty;
    public string DoorNumber { get; set; } = string.Empty;
    public string? Apartment { get; set; }
}
