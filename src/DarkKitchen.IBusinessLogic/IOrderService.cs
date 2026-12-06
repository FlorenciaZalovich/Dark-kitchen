using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IBusinessLogic;

public interface IOrderService
{
    Order Create(Order order);
    Order Prepare(int orderId);
    Order Cancel(int orderId);
    Order Delay(int orderId);
    Order SendOnTheWay(int orderId);
    Order Deliver(int orderId);
    Order NotDeliver(int orderId);
    Order CancelOrder(int orderId, int clientId);
    Order GetById(int orderId);
    Order UpdateStatus(int orderId, OrderStatus status, UserRole userRole);
    IEnumerable<Order> GetByClientId(int clientId, DateTime? dateFrom, DateTime? dateTo, OrderStatus? status);
    IEnumerable<Order> GetByStatus(DateTime? dateFrom, DateTime? dateTo, string? address, OrderStatus? status);
    IEnumerable<(Product Product, int Quantity)> GetTopProducts(DateTime dateFrom, DateTime dateTo);
    IEnumerable<(DateTime Date, int ClientId, decimal Total)> GetSalesGroupedByDate(DateTime dateFrom, DateTime dateTo);
}
