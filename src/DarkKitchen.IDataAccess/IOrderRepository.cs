using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IDataAccess;
public interface IOrderRepository : IDataRepository<Order>
{
    IEnumerable<Order> GetByClientId(int clientId, DateTime? dateFrom, DateTime? dateTo,
        OrderStatus? status);
    IEnumerable<Order> GetByStatus(OrderStatus? status, DateTime? dateFrom, DateTime?
        dateTo, string? address);
    IEnumerable<(Product Product, int Quantity)> GetTopProducts(DateTime dateFrom, DateTime dateTo, int top);
    IEnumerable<(DateTime Date, int ClientId, decimal Total)> GetSalesGroupedByDate(DateTime dateFrom, DateTime dateTo);
}
