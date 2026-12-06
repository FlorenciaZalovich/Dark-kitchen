using DarkKitchen.Domain.Entities;

public class OrderStatusResponse
{
    public string Status { get; set; } = string.Empty;
    public DateTime StatusUpdatedAt { get; set; }

    public static OrderStatusResponse FromDomain(Order order)
    {
        return new OrderStatusResponse
        {
            Status = order.Status.ToString(),
            StatusUpdatedAt = order.StatusUpdatedAt
        };
    }
}
