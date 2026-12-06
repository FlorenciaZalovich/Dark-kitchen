using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess;

public class OrderRepository(DarkKitchenContext context) : IOrderRepository
{
    private readonly DarkKitchenContext _context = context;

    public Order Add(Order entity)
    {
        entity.OrderNumber = _context.Orders.Any()
            ? _context.Orders.Max(o => o.OrderNumber) + 1
            : 1;
        _context.Orders.Add(entity);
        _context.SaveChanges();
        return entity;
    }

    public Order? GetById(int id)
        => BuildBaseQuery()
            .FirstOrDefault(order => order.Id == id);

    public IEnumerable<Order> GetAll()
        => BuildBaseQuery().ToList();

    public Order Update(Order entity)
    {
        _context.Orders.Update(entity);
        _context.SaveChanges();
        return entity;
    }

    public void Delete(int id)
    {
        var order = _context.Orders.Find(id);
        if(order != null)
        {
            _context.Orders.Remove(order);
            _context.SaveChanges();
        }
    }

    public bool Exists(int id)
        => _context.Orders.Any(order => order.Id == id);

    public IEnumerable<Order> GetByClientId(int clientId, DateTime? dateFrom,
        DateTime? dateTo, OrderStatus? status)
    {
        var query = BuildBaseQuery()
            .Where(order => order.ClientId == clientId);

        if(dateFrom.HasValue)
        {
            query = query.Where(order => order.Date >= dateFrom.Value);
        }

        if(dateTo.HasValue)
        {
            query = query.Where(order => order.Date <= dateTo.Value);
        }

        if(status.HasValue)
        {
            query = query.Where(order => order.Status == status.Value);
        }

        return query.ToList();
    }

    public IEnumerable<Order> GetByStatus(OrderStatus? status, DateTime? dateFrom,
        DateTime? dateTo, string? address)
    {
        var query = BuildBaseQuery();

        if(dateFrom.HasValue)
        {
            query = query.Where(order => order.Date >= dateFrom.Value);
        }

        if(dateTo.HasValue)
        {
            query = query.Where(order => order.Date <= dateTo.Value);
        }

        if(status.HasValue)
        {
            query = query.Where(order => order.Status == status.Value);
        }

        if(!string.IsNullOrWhiteSpace(address))
        {
            query = query.Where(order => order.Address.Street.Contains(address));
        }

        return query.ToList();
    }

    public IEnumerable<(Product Product, int Quantity)> GetTopProducts(DateTime dateFrom,
        DateTime dateTo, int top)
        => _context.Orders
            .Include(order => order.Products)
                .ThenInclude(orderProduct => orderProduct.Product)
            .Where(order => order.Date >= dateFrom && order.Date <= dateTo)
            .SelectMany(order => order.Products)
            .AsEnumerable()
            .GroupBy(orderProduct => orderProduct.Product.Id)
            .Select(group => (
                Product: group.First().Product,
                Quantity: group.Sum(orderProduct => orderProduct.Quantity)))
            .OrderByDescending(result => result.Quantity)
            .Take(top)
            .ToList();

    public IEnumerable<(DateTime Date, int ClientId, decimal Total)> GetSalesGroupedByDate(
       DateTime dateFrom, DateTime dateTo)
    {
        var orders = BuildBaseQuery()
            .Where(order => order.Date >= dateFrom && order.Date <= dateTo)
            .AsEnumerable()
            .Where(order => order.DeliveryType != null)
            .ToList();

        return orders
            .GroupBy(order => new { Date = new DateTime(order.Date.Year, order.Date.Month, 1), order.ClientId })
            .Select(group => (
                Date: group.Key.Date,
                ClientId: group.Key.ClientId,
                Total: group.Sum(order => order.Total)))
            .OrderBy(result => result.Date)
            .ThenBy(result => result.ClientId)
            .ToList();
    }

    private IQueryable<Order> BuildBaseQuery()
     => _context.Orders
         .Include(order => order.Products)
             .ThenInclude(orderProduct => orderProduct.Product)
         .Include(order => order.Promotions)
             .ThenInclude(promotion => promotion.Products)
         .Include(order => order.DeliveryType);
}
