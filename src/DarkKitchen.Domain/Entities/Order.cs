namespace DarkKitchen.Domain.Entities;

public class Order
{
    private const string ProductsErrorMessage = "Order must have at least one product.";
    private const string PrepareErrorMessage = "Order must be pending to be prepared.";
    private const string CancelErrorMessage = "Order must be pending to be cancelled.";
    private const string DelayErrorMessage = "Order must be pending to be delayed.";
    private const string SendOnTheWayErrorMessage = "Order must be prepared to be sent on the way.";
    private const string DeliverErrorMessage = "Order must be on the way to be delivered.";
    private const string NotDeliverErrorMessage = "Order must be on the way to be not delivered.";
    private const decimal TaxRate = 1.22m;

    private List<OrderProduct> _products = null!;

    public int Id { get; set; }
    public int ClientId { get; set; }
    public int OrderNumber { get; set; }
    public int DeliveryTypeId { get; set; }
    public DeliveryType DeliveryType { get; set; } = null!; public Address Address { get; set; } = null!;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime Date { get; set; } = DateTime.Now;
    public DateTime StatusUpdatedAt { get; set; } = DateTime.Now;
    public List<Promotion> Promotions { get; set; } = [];

    public List<OrderProduct> Products
    {
        get => _products;
        set
        {
            ValidateProducts(value);
            _products = value;
        }
    }

    public decimal Subtotal => CalculateSubtotal();
    public decimal Total => CalculateTotal();

    public void Prepare()
    {
        ValidateStatuses([OrderStatus.Pending, OrderStatus.Delayed], PrepareErrorMessage);
        Status = OrderStatus.Prepared;
        StatusUpdatedAt = DateTime.Now;
    }

    public void Cancel()
    {
        ValidateStatuses([OrderStatus.Pending, OrderStatus.Delayed], CancelErrorMessage);
        Status = OrderStatus.Cancelled;
        StatusUpdatedAt = DateTime.Now;
    }

    public void SendOnTheWay()
    {
        ValidateStatus(OrderStatus.Prepared, SendOnTheWayErrorMessage);
        Status = OrderStatus.OnTheWay;
        StatusUpdatedAt = DateTime.Now;
    }

    public void Deliver()
    {
        ValidateStatus(OrderStatus.OnTheWay, DeliverErrorMessage);
        Status = OrderStatus.Delivered;
        StatusUpdatedAt = DateTime.Now;
    }

    public void NotDeliver()
    {
        ValidateStatus(OrderStatus.OnTheWay, NotDeliverErrorMessage);
        Status = OrderStatus.NotDelivered;
        StatusUpdatedAt = DateTime.Now;
    }

    private void ValidateProducts(List<OrderProduct> products)
    {
        if(products == null || products.Count == 0)
        {
            throw new ArgumentException(ProductsErrorMessage);
        }
    }

    private void ValidateStatus(OrderStatus expectedStatus, string errorMessage)
    {
        if(Status != expectedStatus)
        {
            throw new InvalidOperationException(errorMessage);
        }
    }

    private decimal CalculateSubtotal()
    {
        decimal subtotal = 0;
        foreach(var orderProduct in _products)
        {
            subtotal += orderProduct.Product.Price * orderProduct.Quantity;
        }

        return subtotal;
    }

    private decimal CalculateTotal()
    {
        return (CalculateSubtotalWithPromotions() * TaxRate) + DeliveryType.Cost;
    }

    public decimal CalculateSubtotalWithPromotions()
    {
        decimal subtotal = 0;
        foreach(var orderProduct in _products)
        {
            subtotal += GetPriceWithPromotion(orderProduct.Product) * orderProduct.Quantity;
        }

        return subtotal;
    }

    public void Delay()
    {
        ValidateStatus(OrderStatus.Pending, DelayErrorMessage);
        Status = OrderStatus.Delayed;
        StatusUpdatedAt = DateTime.Now;
    }

    private decimal GetPriceWithPromotion(Product product)
    {
        var promotion = Promotions
            .Where(p => p.Products.Any(pr => pr.Id == product.Id))
            .OrderByDescending(p => p.DiscountPercentage)
            .FirstOrDefault();

        if(promotion != null)
        {
            return product.Price * (1 - (promotion.DiscountPercentage / 100m));
        }

        return product.Price;
    }

    private void ValidateStatuses(List<OrderStatus> expectedStatuses, string errorMessage)
    {
        if(!expectedStatuses.Contains(Status))
        {
            throw new InvalidOperationException(errorMessage);
        }
    }
}
