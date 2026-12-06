using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;
using Moq;

[TestClass]
public class OrderServiceTest
{
    private Mock<IOrderRepository> _orderRepositoryMock = null!;
    private Mock<IProductRepository> _productRepositoryMock = null!;
    private Mock<IPromotionRepository> _promotionRepositoryMock = null!;
    private Mock<IDeliveryTypeRepository> _deliveryTypeRepositoryMock = null!;
    private IOrderService _orderService = null!;

    private static DeliveryType GetValidDeliveryType() => new()
    {
        Id = 1,
        Name = "Express",
        Cost = 150
    };

    private static Order GetValidOrder() => new()
    {
        ClientId = 1,
        DeliveryTypeId = 1,
        Address = new Address
        {
            Street = "Av. Italia",
            DoorNumber = "1234",
            Apartment = "301"
        },
        Products =
        [
            new OrderProduct
            {
                Product = new Product
                {
                    Id = 1,
                    Code = "PROD1",
                    Name = "Hamburguesa clasica",
                    Description = "Hamburguesa con queso cheddar y papas fritas",
                    CommercialLine = CommercialLine.ComboBurgers,
                    Category = Category.Fritos,
                    Photos = ["foto1.jpg"],
                    Price = 250,
                    IsActive = true
                },
                Quantity = 2
            }

        ]
    };

    [TestInitialize]
    public void Setup()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>(MockBehavior.Strict);
        _productRepositoryMock = new Mock<IProductRepository>(MockBehavior.Strict);
        _promotionRepositoryMock = new Mock<IPromotionRepository>(MockBehavior.Strict);
        _deliveryTypeRepositoryMock = new Mock<IDeliveryTypeRepository>(MockBehavior.Strict);
        _orderService = new OrderService(
            _orderRepositoryMock.Object,
            _productRepositoryMock.Object,
            _promotionRepositoryMock.Object,
            _deliveryTypeRepositoryMock.Object);
    }

    [TestMethod]
    public void Create_WithValidOrder_ShouldReturnOrder()
    {
        var order = GetValidOrder();
        var product = order.Products.First().Product;
        _productRepositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _promotionRepositoryMock.Setup(r => r.GetActiveForProducts(It.IsAny<DateTime>(), It.IsAny<IEnumerable<int>>())).Returns([]);
        _deliveryTypeRepositoryMock.Setup(r => r.GetById(1)).Returns(GetValidDeliveryType());
        _orderRepositoryMock.Setup(r => r.Add(order)).Returns(order);

        var result = _orderService.Create(order);

        Assert.AreEqual(order, result);
    }

    [TestMethod]
    public void Create_WithNonExistingProduct_ShouldThrowException()
    {
        var order = GetValidOrder();
        _productRepositoryMock.Setup(r => r.GetById(1)).Returns((Product)null!);
        _deliveryTypeRepositoryMock.Setup(r => r.GetById(1)).Returns(GetValidDeliveryType());

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.Create(order));
    }

    [TestMethod]
    public void Create_WithInactiveProduct_ShouldThrowException()
    {
        var order = GetValidOrder();
        var product = order.Products.First().Product;
        product.IsActive = false;
        _productRepositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _deliveryTypeRepositoryMock.Setup(r => r.GetById(1)).Returns(GetValidDeliveryType());

        Assert.ThrowsException<InvalidOperationException>(() => _orderService.Create(order));
    }

    [TestMethod]
    public void Create_WithEmptyProducts_ShouldThrowException()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryTypeId = 1,
            Address = new Address { Street = "Av. Italia", DoorNumber = "1234", Apartment = "301" }
        };

        Assert.ThrowsException<ArgumentException>(() => order.Products = []);
    }

    [TestMethod]
    public void Create_WithNonExistingDeliveryType_ShouldThrowException()
    {
        var order = GetValidOrder();
        var product = order.Products.First().Product;
        _productRepositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _promotionRepositoryMock.Setup(r => r.GetActiveForProducts(It.IsAny<DateTime>(), It.IsAny<IEnumerable<int>>())).Returns([]);
        _deliveryTypeRepositoryMock.Setup(r => r.GetById(1)).Returns((DeliveryType)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.Create(order));
    }

    [TestMethod]
    public void Prepare_WithPendingOrder_ShouldReturnPreparedOrder()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.Prepare(1);

        Assert.AreEqual(OrderStatus.Prepared, result.Status);
    }

    [TestMethod]
    public void Prepare_WithNonExistingOrder_ShouldThrowException()
    {
        _orderRepositoryMock.Setup(r => r.GetById(99)).Returns((Order)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.Prepare(99));
    }

    [TestMethod]
    public void Prepare_WithNonPendingOrder_ShouldThrowException()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);

        Assert.ThrowsException<InvalidOperationException>(() => _orderService.Prepare(1));
    }

    [TestMethod]
    public void Cancel_WithPendingOrder_ShouldReturnCancelledOrder()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.Cancel(1);

        Assert.AreEqual(OrderStatus.Cancelled, result.Status);
    }

    [TestMethod]
    public void Cancel_WithNonExistingOrder_ShouldThrowException()
    {
        _orderRepositoryMock.Setup(r => r.GetById(99)).Returns((Order)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.Cancel(99));
    }

    [TestMethod]
    public void Cancel_WithNonPendingOrder_ShouldThrowException()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);

        Assert.ThrowsException<InvalidOperationException>(() => _orderService.Cancel(1));
    }

    [TestMethod]
    public void Cancel_WithDelayedOrder_ShouldReturnCancelledOrder()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Delay();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.Cancel(1);

        Assert.AreEqual(OrderStatus.Cancelled, result.Status);
    }

    [TestMethod]
    public void SendOnTheWay_WithPreparedOrder_ShouldReturnOnTheWayOrder()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.SendOnTheWay(1);

        Assert.AreEqual(OrderStatus.OnTheWay, result.Status);
    }

    [TestMethod]
    public void SendOnTheWay_WithNonExistingOrder_ShouldThrowException()
    {
        _orderRepositoryMock.Setup(r => r.GetById(99)).Returns((Order)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.SendOnTheWay(99));
    }

    [TestMethod]
    public void SendOnTheWay_WithNonPreparedOrder_ShouldThrowException()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);

        Assert.ThrowsException<InvalidOperationException>(() => _orderService.SendOnTheWay(1));
    }

    [TestMethod]
    public void Deliver_WithOnTheWayOrder_ShouldReturnDeliveredOrder()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        order.SendOnTheWay();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.Deliver(1);

        Assert.AreEqual(OrderStatus.Delivered, result.Status);
    }

    [TestMethod]
    public void Deliver_WithNonExistingOrder_ShouldThrowException()
    {
        _orderRepositoryMock.Setup(r => r.GetById(99)).Returns((Order)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.Deliver(99));
    }

    [TestMethod]
    public void Deliver_WithNonOnTheWayOrder_ShouldThrowException()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);

        Assert.ThrowsException<InvalidOperationException>(() => _orderService.Deliver(1));
    }

    [TestMethod]
    public void NotDeliver_WithOnTheWayOrder_ShouldReturnNotDeliveredOrder()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        order.SendOnTheWay();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.NotDeliver(1);

        Assert.AreEqual(OrderStatus.NotDelivered, result.Status);
    }

    [TestMethod]
    public void NotDeliver_WithNonExistingOrder_ShouldThrowException()
    {
        _orderRepositoryMock.Setup(r => r.GetById(99)).Returns((Order)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.NotDeliver(99));
    }

    [TestMethod]
    public void NotDeliver_WithNonOnTheWayOrder_ShouldThrowException()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);

        Assert.ThrowsException<InvalidOperationException>(() => _orderService.NotDeliver(1));
    }

    [TestMethod]
    public void GetById_WithValidId_ShouldReturnOrder()
    {
        var order = GetValidOrder();
        order.Id = 1;
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);

        var result = _orderService.GetById(1);

        Assert.AreEqual(order, result);
    }

    [TestMethod]
    public void GetById_WithNonExistingId_ShouldThrowException()
    {
        _orderRepositoryMock.Setup(r => r.GetById(99)).Returns((Order)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.GetById(99));
    }

    [TestMethod]
    public void GetByClient_WithValidClientId_ShouldReturnOrders()
    {
        var orders = new List<Order> { GetValidOrder() };
        _orderRepositoryMock.Setup(r => r.GetByClientId(1, null, null, null)).Returns(orders);

        var result = _orderService.GetByClientId(1, null, null, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetByClient_WithDateFilter_ShouldReturnFilteredOrders()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        var orders = new List<Order> { GetValidOrder() };
        _orderRepositoryMock.Setup(r => r.GetByClientId(1, dateFrom, dateTo, null)).Returns(orders);

        var result = _orderService.GetByClientId(1, dateFrom, dateTo, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetByClient_WithNoResults_ShouldReturnEmptyList()
    {
        _orderRepositoryMock.Setup(r => r.GetByClientId(99, null, null, null)).Returns([]);

        var result = _orderService.GetByClientId(99, null, null, null);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetByDateRange_WithValidDates_ShouldReturnOrders()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        var orders = new List<Order> { GetValidOrder() };
        _orderRepositoryMock.Setup(r => r.GetByStatus(null, dateFrom, dateTo, null)).Returns(orders);

        var result = _orderService.GetByStatus(dateFrom, dateTo, null, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetByDateRange_WithAddressFilter_ShouldReturnFilteredOrders()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        var orders = new List<Order> { GetValidOrder() };
        _orderRepositoryMock.Setup(r => r.GetByStatus(null, dateFrom, dateTo, "Av. Italia")).Returns(orders);

        var result = _orderService.GetByStatus(dateFrom, dateTo, "Av. Italia", null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetByDateRange_WithNoResults_ShouldReturnEmptyList()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        _orderRepositoryMock.Setup(r => r.GetByStatus(null, dateFrom, dateTo, null)).Returns([]);

        var result = _orderService.GetByStatus(dateFrom, dateTo, null, null);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetTopProducts_WithValidDates_ShouldReturnTop5Products()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        var topProducts = new List<(Product Product, int Quantity)>
        {
            (new Product
            {
                Id = 1,
                Code = "PROD1",
                Name = "Hamburguesa clasica",
                Description = "Hamburguesa con queso cheddar y papas fritas",
                CommercialLine = CommercialLine.ComboBurgers,
                Category = Category.Fritos,
                Photos = ["foto1.jpg"],
                Price = 250
            }, 10)
        };
        _orderRepositoryMock.Setup(r => r.GetTopProducts(dateFrom, dateTo, 5)).Returns(topProducts);

        var result = _orderService.GetTopProducts(dateFrom, dateTo);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetTopProducts_WithNoResults_ShouldReturnEmptyList()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        _orderRepositoryMock.Setup(r => r.GetTopProducts(dateFrom, dateTo, 5)).Returns(new List<(Product, int)>());

        var result = _orderService.GetTopProducts(dateFrom, dateTo);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetSalesGroupedByDate_WithValidDates_ShouldReturnGroupedSales()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        var sales = new List<(DateTime Date, int ClientId, decimal Total)>
        {
            (new DateTime(2026, 1, 15), 1, 5000),
            (new DateTime(2026, 1, 20), 2, 4000)
        };
        _orderRepositoryMock.Setup(r => r.GetSalesGroupedByDate(dateFrom, dateTo)).Returns(sales);

        var result = _orderService.GetSalesGroupedByDate(dateFrom, dateTo);

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void GetSalesGroupedByDate_WithNoResults_ShouldReturnEmptyList()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        _orderRepositoryMock.Setup(r => r.GetSalesGroupedByDate(dateFrom, dateTo)).Returns(new List<(DateTime, int, decimal)>());

        var result = _orderService.GetSalesGroupedByDate(dateFrom, dateTo);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetSalesGroupedByDate_WithMultipleMonths_ShouldReturnGroupedSales()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 2, 28);
        var sales = new List<(DateTime Date, int ClientId, decimal Total)>
        {
            (new DateTime(2026, 1, 10), 1, 1000),
            (new DateTime(2026, 2, 10), 2, 2000)
        };
        _orderRepositoryMock.Setup(r => r.GetSalesGroupedByDate(dateFrom, dateTo)).Returns(sales);

        var result = _orderService.GetSalesGroupedByDate(dateFrom, dateTo);

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void GetByStatus_WithStatusFilter_ShouldReturnFilteredOrders()
    {
        var dateFrom = new DateTime(2026, 1, 1);
        var dateTo = new DateTime(2026, 1, 31);
        var orders = new List<Order> { GetValidOrder() };
        _orderRepositoryMock.Setup(r => r.GetByStatus(OrderStatus.Prepared, dateFrom, dateTo, null)).Returns(orders);

        var result = _orderService.GetByStatus(dateFrom, dateTo, null, OrderStatus.Prepared);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void UpdateStatus_ToPrepared_CallsPrepare()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.UpdateStatus(1, OrderStatus.Prepared, UserRole.Dispatcher);

        Assert.AreEqual(OrderStatus.Prepared, result.Status);
    }

    [TestMethod]
    public void UpdateStatus_ToCancelled_CallsCancel()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.UpdateStatus(1, OrderStatus.Cancelled, UserRole.Admin);

        Assert.AreEqual(OrderStatus.Cancelled, result.Status);
    }

    [TestMethod]
    public void UpdateStatus_ToOnTheWay_CallsSendOnTheWay()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.UpdateStatus(1, OrderStatus.OnTheWay, UserRole.Dispatcher);

        Assert.AreEqual(OrderStatus.OnTheWay, result.Status);
    }

    [TestMethod]
    public void UpdateStatus_InvalidStatus_ShouldThrow()
    {
        Assert.ThrowsException<InvalidOperationException>(() =>
            _orderService.UpdateStatus(1, (OrderStatus)999, UserRole.Admin));
    }

    [TestMethod]
    public void UpdateStatus_ToDelivered_ShouldWork()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        order.SendOnTheWay();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.UpdateStatus(1, OrderStatus.Delivered, UserRole.Dispatcher);

        Assert.AreEqual(OrderStatus.Delivered, result.Status);
    }

    [TestMethod]
    public void UpdateStatus_ToNotDelivered_ShouldWork()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        order.SendOnTheWay();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.UpdateStatus(1, OrderStatus.NotDelivered, UserRole.Dispatcher);

        Assert.AreEqual(OrderStatus.NotDelivered, result.Status);
    }

    [TestMethod]
    public void CancelOrder_WithValidClientId_ReturnsCancelledOrder()
    {
        var order = GetValidOrder();
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(order.Id)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(It.IsAny<Order>())).Returns(order);

        var result = _orderService.CancelOrder(order.Id, 1);

        Assert.AreEqual(OrderStatus.Cancelled, result.Status);
    }

    [TestMethod]
    public void CancelOrder_WithWrongClientId_ThrowsForbiddenException()
    {
        var order = GetValidOrder();
        _orderRepositoryMock.Setup(r => r.GetById(order.Id)).Returns(order);

        Assert.ThrowsException<ForbiddenException>(() => _orderService.CancelOrder(order.Id, 99));
    }

    [TestMethod]
    public void Delay_WithPendingOrder_ShouldReturnDelayedOrder()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.Delay(1);

        Assert.AreEqual(OrderStatus.Delayed, result.Status);
    }

    [TestMethod]
    public void Delay_WithNonExistingOrder_ShouldThrowException()
    {
        _orderRepositoryMock.Setup(r => r.GetById(99)).Returns((Order)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _orderService.Delay(99));
    }

    [TestMethod]
    public void Delay_WithNonPendingOrder_ShouldThrowException()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        order.Prepare();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);

        Assert.ThrowsException<InvalidOperationException>(() => _orderService.Delay(1));
    }

    [TestMethod]
    public void UpdateStatus_ToDelayed_CallsDelay()
    {
        var order = GetValidOrder();
        order.Id = 1;
        order.DeliveryType = GetValidDeliveryType();
        _orderRepositoryMock.Setup(r => r.GetById(1)).Returns(order);
        _orderRepositoryMock.Setup(r => r.Update(order)).Returns(order);

        var result = _orderService.UpdateStatus(1, OrderStatus.Delayed, UserRole.Dispatcher);

        Assert.AreEqual(OrderStatus.Delayed, result.Status);
    }

    [TestMethod]
    public void UpdateStatus_ToCancelled_WithNonAdmin_ThrowsUnauthorized()
    {
        Assert.ThrowsException<UnauthorizedAccessException>(() =>
            _orderService.UpdateStatus(1, OrderStatus.Cancelled, UserRole.Dispatcher));
    }

    [TestMethod]
    public void GetByClientId_WithDateFromGreaterThanDateTo_ThrowsException()
    {
        var dateFrom = new DateTime(2026, 1, 31);
        var dateTo = new DateTime(2026, 1, 1);

        Assert.ThrowsException<ArgumentException>(() =>
            _orderService.GetByClientId(1, dateFrom, dateTo, null));
    }

    [TestMethod]
    public void GetByStatus_WithNullDateFrom_ThrowsException()
    {
        var dateTo = new DateTime(2026, 1, 31);

        Assert.ThrowsException<ArgumentException>(() =>
            _orderService.GetByStatus(null, dateTo, null, null));
    }

    [TestMethod]
    public void GetByStatus_WithNullDateTo_ThrowsException()
    {
        var dateFrom = new DateTime(2026, 1, 1);

        Assert.ThrowsException<ArgumentException>(() =>
            _orderService.GetByStatus(dateFrom, null, null, null));
    }

    [TestMethod]
    public void GetByStatus_WithDateFromGreaterThanDateTo_ThrowsException()
    {
        var dateFrom = new DateTime(2026, 1, 31);
        var dateTo = new DateTime(2026, 1, 1);

        Assert.ThrowsException<ArgumentException>(() =>
            _orderService.GetByStatus(dateFrom, dateTo, null, null));
    }

    [TestMethod]
    public void CancelOrder_WithNonExistingOrder_ThrowsException()
    {
        _orderRepositoryMock.Setup(r => r.GetById(99)).Returns((Order)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _orderService.CancelOrder(99, 1));
    }
}
