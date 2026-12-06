using DarkKitchen.Domain.Entities;
using DomainUser = DarkKitchen.Domain.Entities.User;
public class ClientOrderResponse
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
    public int ProductCount { get; set; }

    public static ClientOrderResponse FromDomain(Order order, DomainUser client) => new ClientOrderResponse
    {
        Id = order.Id,
        OrderNumber = order.OrderNumber,
        ClientId = order.ClientId,
        ClientName = client.Name,
        ClientSurname = client.Surname,
        ClientEmail = client.Email,
        Date = order.Date,
        Status = order.Status.ToString(),
        Total = order.Total,
        ProductCount = order.Products.Sum(p => p.Quantity)
    };
}
