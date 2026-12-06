using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;

namespace DarkKitchen.BusinessLogic.Services;

public class OrderService(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    IPromotionRepository promotionRepository,
    IDeliveryTypeRepository deliveryTypeRepository) : IOrderService
{
    private const int TopProductsCount = 5;

    private readonly IOrderRepository _orderRepository = orderRepository;
    private readonly IProductRepository _productRepository = productRepository;
    private readonly IPromotionRepository _promotionRepository = promotionRepository;
    private readonly IDeliveryTypeRepository _deliveryTypeRepository = deliveryTypeRepository;

    public Order Create(Order order)
    {
        ValidateProductsNotEmpty(order);
        LoadProducts(order);
        ValidateProductsAreActive(order);
        LoadDeliveryType(order);
        ApplyPromotions(order);
        return _orderRepository.Add(order);
    }

    public Order Delay(int orderId) => ExecuteTransition(orderId, o => o.Delay());

    public Order Prepare(int orderId) => ExecuteTransition(orderId, o => o.Prepare());

    public Order Cancel(int orderId) => ExecuteTransition(orderId, o => o.Cancel());

    public Order SendOnTheWay(int orderId) => ExecuteTransition(orderId, o => o.SendOnTheWay());

    public Order Deliver(int orderId) => ExecuteTransition(orderId, o => o.Deliver());

    public Order NotDeliver(int orderId) => ExecuteTransition(orderId, o => o.NotDeliver());

    public Order CancelOrder(int orderId, int clientId)
    {
        var order = _orderRepository.GetById(orderId);
        ValidateOrderExists(order);
        if(order!.ClientId != clientId)
        {
            throw new ForbiddenException("You can only cancel your own orders.");
        }

        order.Cancel();
        return _orderRepository.Update(order);
    }

    public Order UpdateStatus(int orderId, OrderStatus newStatus, UserRole userRole)
    {
        if(newStatus == OrderStatus.Cancelled && userRole != UserRole.Admin)
        {
            throw new UnauthorizedAccessException("Only admins can cancel orders.");
        }

        return newStatus switch
        {
            OrderStatus.Prepared => Prepare(orderId),
            OrderStatus.Cancelled => Cancel(orderId),
            OrderStatus.Delayed => Delay(orderId),
            OrderStatus.OnTheWay => SendOnTheWay(orderId),
            OrderStatus.Delivered => Deliver(orderId),
            OrderStatus.NotDelivered => NotDeliver(orderId),
            _ => throw new InvalidOperationException("Invalid status transition.")
        };
    }

    public Order GetById(int orderId)
    {
        var order = _orderRepository.GetById(orderId);
        ValidateOrderExists(order);
        return order!;
    }

    public IEnumerable<Order> GetByClientId(int clientId, DateTime? dateFrom, DateTime? dateTo, OrderStatus? status)
    {
        if(dateFrom.HasValue && dateTo.HasValue && dateFrom > dateTo)
        {
            throw new ArgumentException("dateFrom debe ser anterior a dateTo.");
        }

        return _orderRepository.GetByClientId(clientId, dateFrom, dateTo, status);
    }

    public IEnumerable<Order> GetByStatus(DateTime? dateFrom, DateTime? dateTo, string? address, OrderStatus? status)
    {
        if(dateFrom == null || dateTo == null)
        {
            throw new ArgumentException("dateFrom y dateTo son requeridos.");
        }

        if(dateFrom > dateTo)
        {
            throw new ArgumentException("dateFrom debe ser anterior a dateTo.");
        }

        return _orderRepository.GetByStatus(status, dateFrom.Value, dateTo.Value, address);
    }

    public IEnumerable<(Product Product, int Quantity)> GetTopProducts(DateTime dateFrom, DateTime dateTo)
        => _orderRepository.GetTopProducts(dateFrom, dateTo, TopProductsCount);

    public IEnumerable<(DateTime Date, int ClientId, decimal Total)> GetSalesGroupedByDate(DateTime dateFrom, DateTime dateTo)
        => _orderRepository.GetSalesGroupedByDate(dateFrom, dateTo);

    private Order ExecuteTransition(int orderId, Action<Order> transition)
    {
        var order = _orderRepository.GetById(orderId);
        ValidateOrderExists(order);
        transition(order!);
        return _orderRepository.Update(order!);
    }

    private void LoadDeliveryType(Order order)
    {
        var deliveryType = _deliveryTypeRepository.GetById(order.DeliveryTypeId)
            ?? throw new KeyNotFoundException($"DeliveryType with id {order.DeliveryTypeId} not found.");
        order.DeliveryType = deliveryType;
    }

    private void ValidateProductsNotEmpty(Order order)
    {
        if(order.Products == null || !order.Products.Any())
        {
            throw new InvalidOperationException("Order must have at least one product.");
        }
    }

    private void LoadProducts(Order order)
    {
        foreach(var orderProduct in order.Products)
        {
            var product = _productRepository.GetById(orderProduct.Product.Id)
                ?? throw new KeyNotFoundException($"Product with id {orderProduct.Product.Id} not found.");
            orderProduct.Product = product;
        }
    }

    private void ValidateProductsAreActive(Order order)
    {
        foreach(var orderProduct in order.Products)
        {
            if(!orderProduct.Product.IsActive)
            {
                throw new InvalidOperationException($"Product '{orderProduct.Product.Name}' is inactive.");
            }
        }
    }

    private void ApplyPromotions(Order order)
    {
        var productIds = order.Products.Select(p => p.Product.Id).ToList();
        var activePromotions = _promotionRepository.GetActiveForProducts(DateTime.Now, productIds);
        order.Promotions = activePromotions.ToList();
    }

    private static void ValidateOrderExists(Order? order)
    {
        if(order == null)
        {
            throw new KeyNotFoundException("Order not found.");
        }
    }
}
