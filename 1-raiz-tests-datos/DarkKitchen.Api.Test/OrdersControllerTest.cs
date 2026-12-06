using DarkKitchen.Api.Controllers;
using DarkKitchen.Api.Models.Orders;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class OrdersControllerTest
{
    private Mock<IOrderService> _orderServiceMock = null!;
    private Mock<IUserService> _userServiceMock = null!;
    private OrdersController _controller = null!;

    private static DeliveryType GetValidDeliveryType() => new()
    {
        Id = 1,
        Name = "Express",
        Cost = 150
    };

    private static User GetValidUser() => new()
    {
        Id = 1,
        Name = "Juan",
        Surname = "Perez",
        Email = "juan@email.com",
        Password = "Pass@19283746A!",
        Phone = "+59891234567"
    };

    private static Order GetValidOrder() => new()
    {
        Id = 1,
        ClientId = 1,
        OrderNumber = 1,
        Status = OrderStatus.Pending,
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

        ],
        DeliveryTypeId = 1,
        DeliveryType = GetValidDeliveryType(),
        Address = new Address { Street = "18 de Julio", DoorNumber = "1234", Apartment = "101" }
    };

    [TestInitialize]
    public void Setup()
    {
        _orderServiceMock = new Mock<IOrderService>(MockBehavior.Strict);
        _userServiceMock = new Mock<IUserService>(MockBehavior.Strict);
        _controller = new OrdersController(_orderServiceMock.Object, _userServiceMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Items["user"] = GetValidUser();
    }

    [TestMethod]
    public void Create_WithValidOrder_Returns201Created()
    {
        var order = GetValidOrder();
        _orderServiceMock.Setup(s => s.Create(It.IsAny<Order>())).Returns(order);

        var result = _controller.Create(new OrderRequest
        {
            ClientId = 1,
            DeliveryTypeId = 1,
            Address = new AddressRequest { Street = "18 de Julio", DoorNumber = "1234" },
            Products = [new OrderProductRequest { ProductId = 1, Quantity = 1 }]
        });

        var created = result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(201, created.StatusCode);
    }

    [TestMethod]
    public void GetById_WithExistingOrder_ReturnsOk()
    {
        var order = GetValidOrder();
        var client = GetValidUser();
        _orderServiceMock.Setup(s => s.GetById(1)).Returns(order);
        _userServiceMock.Setup(s => s.GetById(order.ClientId)).Returns(client);

        var result = _controller.GetById(1);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Prepare_WithValidOrderId_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.Prepared;
        _orderServiceMock
            .Setup(s => s.UpdateStatus(1, OrderStatus.Prepared, It.IsAny<UserRole>()))
            .Returns(order);

        var result = _controller.UpdateStatus(1, new UpdateOrderStatusRequest { Status = OrderStatus.Prepared });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Cancel_WithValidOrderId_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.Cancelled;
        _orderServiceMock
            .Setup(s => s.UpdateStatus(1, OrderStatus.Cancelled, It.IsAny<UserRole>()))
            .Returns(order);

        var result = _controller.UpdateStatus(1, new UpdateOrderStatusRequest { Status = OrderStatus.Cancelled });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void SendOnTheWay_WithValidOrderId_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.OnTheWay;
        _orderServiceMock
            .Setup(s => s.UpdateStatus(1, OrderStatus.OnTheWay, It.IsAny<UserRole>()))
            .Returns(order);

        var result = _controller.UpdateStatus(1, new UpdateOrderStatusRequest { Status = OrderStatus.OnTheWay });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Deliver_WithValidOrderId_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.Delivered;
        _orderServiceMock
            .Setup(s => s.UpdateStatus(1, OrderStatus.Delivered, It.IsAny<UserRole>()))
            .Returns(order);

        var result = _controller.UpdateStatus(1, new UpdateOrderStatusRequest { Status = OrderStatus.Delivered });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void NotDeliver_WithValidOrderId_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.NotDelivered;
        _orderServiceMock
            .Setup(s => s.UpdateStatus(1, OrderStatus.NotDelivered, It.IsAny<UserRole>()))
            .Returns(order);

        var result = _controller.UpdateStatus(1, new UpdateOrderStatusRequest { Status = OrderStatus.NotDelivered });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetTopProducts_WithValidDateRange_ReturnsOk()
    {
        var dateFrom = DateTime.Today;
        var dateTo = DateTime.Today.AddDays(7);
        _orderServiceMock.Setup(s => s.GetTopProducts(dateFrom, dateTo))
            .Returns([(GetValidOrder().Products.First().Product, 10)]);

        var result = _controller.GetTopProducts(dateFrom, dateTo);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void ClientOrderResponse_FromDomain_ReturnsCorrectValues()
    {
        var order = new Order
        {
            OrderNumber = 10,
            ClientId = 1,
            Date = new DateTime(2026, 1, 1),
            Status = OrderStatus.Prepared,
            DeliveryType = GetValidDeliveryType(),
            Products =
            [
                new OrderProduct { Quantity = 2, Product = new Product { Price = 100 } },
                new OrderProduct { Quantity = 3, Product = new Product { Price = 100 } }
            ]
        };

        var user = new User
        {
            Id = 1,
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@email.com"
        };

        var result = ClientOrderResponse.FromDomain(order, user);

        Assert.AreEqual(10, result.OrderNumber);
        Assert.AreEqual(1, result.ClientId);
        Assert.AreEqual("Juan", result.ClientName);
        Assert.AreEqual("Perez", result.ClientSurname);
        Assert.AreEqual("juan@email.com", result.ClientEmail);
        Assert.AreEqual(order.Date, result.Date);
        Assert.AreEqual("Prepared", result.Status);
        Assert.AreEqual(order.Total, result.Total);
        Assert.AreEqual(5, result.ProductCount);
    }

    [TestMethod]
    public void ClientOrderResponse_FromDomain_ReturnsProductCountCorrectly_WithSingleProduct()
    {
        var order = new Order
        {
            OrderNumber = 1,
            ClientId = 1,
            Status = OrderStatus.Pending,
            DeliveryType = GetValidDeliveryType(),
            Products = [new OrderProduct { Quantity = 1, Product = new Product { Price = 100 } }]
        };

        var user = new User { Name = "Ana", Surname = "Lopez", Email = "ana@email.com" };

        var result = ClientOrderResponse.FromDomain(order, user);

        Assert.AreEqual(1, result.ProductCount);
    }

    [TestMethod]
    public void DispatcherOrderResponse_FromDomain_ReturnsCorrectValues()
    {
        var order = new Order
        {
            OrderNumber = 5,
            ClientId = 1,
            Date = new DateTime(2026, 1, 1),
            Status = OrderStatus.Prepared,
            DeliveryType = GetValidDeliveryType(),
            Products =
            [
                new OrderProduct { Quantity = 2, Product = new Product { Code = "PROD01", Name = "Producto 1", Price = 100 } },
                new OrderProduct { Quantity = 1, Product = new Product { Code = "PROD02", Name = "Producto 2", Price = 200 } }
            ]
        };

        var user = new User { Id = 1, Name = "Juan", Surname = "Perez", Email = "juan@email.com" };

        var result = DispatcherOrderResponse.FromDomain(order, user);

        Assert.AreEqual(5, result.OrderNumber);
        Assert.AreEqual(1, result.ClientId);
        Assert.AreEqual("Juan", result.ClientName);
        Assert.AreEqual("Perez", result.ClientSurname);
        Assert.AreEqual("juan@email.com", result.ClientEmail);
        Assert.AreEqual(order.Date, result.Date);
        Assert.AreEqual("Prepared", result.Status);
        Assert.AreEqual(2, result.Products.Count);
    }

    [TestMethod]
    public void DispatcherOrderProductResponse_FromDomain_ReturnsCorrectValues()
    {
        var orderProduct = new OrderProduct
        {
            Quantity = 3,
            Product = new Product { Code = "PROD01", Name = "Producto 1", Price = 150 }
        };

        var result = DispatcherOrderProductResponse.FromDomain(orderProduct);

        Assert.AreEqual("PROD01", result.Code);
        Assert.AreEqual("Producto 1", result.Name);
        Assert.AreEqual(3, result.Quantity);
        Assert.AreEqual(150, result.Price);
    }

    [TestMethod]
    public void SalesReportResponse_FromDomain_ReturnsCorrectGroupingAndTotals()
    {
        var sales = new List<(DateTime, int, decimal)>
        {
            (new DateTime(2026, 1, 1), 1, 100),
            (new DateTime(2026, 1, 15), 1, 200),
            (new DateTime(2026, 2, 1), 2, 300)
        };

        User GetUser(int id) => new() { Id = id, Name = $"Name{id}", Surname = $"Surname{id}" };

        var result = SalesReportResponse.FromDomain(sales, GetUser);

        Assert.AreEqual(2, result.Periods.Count);
        Assert.AreEqual(600, result.GeneralTotal);
    }

    [TestMethod]
    public void SalesReportResponse_FromDomain_WhenUserNotFound_UsesFallbackName()
    {
        var sales = new List<(DateTime, int, decimal)> { (new DateTime(2026, 1, 1), 99, 100) };
        User GetUser(int id) => null!;

        var result = SalesReportResponse.FromDomain(sales, GetUser);

        Assert.AreEqual("Client 99", result.Periods.First().Clients.First().ClientName);
    }

    [TestMethod]
    public void SalesReportResponse_FromDomain_WhenGetUserThrows_UsesFallbackName()
    {
        var sales = new List<(DateTime, int, decimal)> { (new DateTime(2026, 1, 1), 50, 100) };
        User GetUser(int id) => throw new Exception();

        var result = SalesReportResponse.FromDomain(sales, GetUser);

        Assert.AreEqual("Client 50", result.Periods.First().Clients.First().ClientName);
    }

    [TestMethod]
    public void GetByMine_WithAuthenticatedUser_ReturnsOk()
    {
        var user = GetValidUser();
        _controller.HttpContext.Items["user"] = user;
        var orders = new List<Order> { GetValidOrder() };
        _orderServiceMock.Setup(s => s.GetByClientId(1, null, null, null)).Returns(orders);
        _userServiceMock.Setup(s => s.GetById(1)).Returns(user);

        var result = _controller.GetMine(null, null, null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetByStatus_WithoutDates_ThrowsException()
    {
        _orderServiceMock
            .Setup(s => s.GetByStatus(null, null, null, null))
            .Throws(new ArgumentException("dateFrom y dateTo son requeridos."));

        Assert.ThrowsException<ArgumentException>(() =>
            _controller.GetByStatus(null, null, null, null));
    }

    [TestMethod]
    public void GetByStatus_WithValidDates_ReturnsOk()
    {
        var orders = new List<Order> { GetValidOrder() };
        _orderServiceMock
            .Setup(s => s.GetByStatus(It.IsAny<DateTime?>(), It.IsAny<DateTime?>(), null, null))
            .Returns(orders);
        _userServiceMock.Setup(s => s.TryGetById(It.IsAny<int>())).Returns(GetValidUser());

        var result = _controller.GetByStatus(DateTime.Today, DateTime.Today, null, null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetSalesGroupedByDate_WithValidDates_ReturnsOk()
    {
        var sales = new List<(DateTime, int, decimal)> { (DateTime.Today, 1, 100) };
        _orderServiceMock
            .Setup(s => s.GetSalesGroupedByDate(It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .Returns(sales);
        _userServiceMock.Setup(s => s.GetById(It.IsAny<int>())).Returns(GetValidUser());

        var result = _controller.GetSalesGroupedByDate(DateTime.Today, DateTime.Today);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void OrderResponse_DeliveryType_ShouldMapName()
    {
        var order = GetValidOrder();
        var result = OrderResponse.FromDomain(order, GetValidUser());
        Assert.AreEqual("Express", result.DeliveryType);
    }

    [TestMethod]
    public void OrderProductResponse_WithoutPromotions_UsesBasePrice()
    {
        var product = new Product { Code = "PROD01", Name = "Producto valido", Price = 100 };
        var orderProduct = new OrderProduct { Product = product, Quantity = 2 };

        var result = OrderProductResponse.FromDomain(orderProduct, []);

        Assert.AreEqual(100, result.Price);
    }

    [TestMethod]
    public void OrderProductResponse_WithPromotion_ShouldSetPromotionFields()
    {
        var product = new Product { Id = 1, Code = "PROD01", Name = "Producto valido", Price = 100 };
        var promotion = new Promotion { Name = "Promo1", DiscountPercentage = 20, Products = [product] };
        var orderProduct = new OrderProduct { Product = product, Quantity = 1 };

        var result = OrderProductResponse.FromDomain(orderProduct, [promotion]);

        Assert.AreEqual("Promo1", result.PromotionApplied);
        Assert.AreEqual(20, result.DiscountPercentage);
    }

    [TestMethod]
    public void OrderProductResponse_WithoutPromotion_ShouldReturnNulls()
    {
        var product = new Product { Id = 1, Code = "PROD01", Name = "Producto valido", Price = 100 };
        var orderProduct = new OrderProduct { Product = product, Quantity = 1 };

        var result = OrderProductResponse.FromDomain(orderProduct, []);

        Assert.IsNull(result.PromotionApplied);
        Assert.IsNull(result.DiscountPercentage);
    }

    [TestMethod]
    public void OrderProductResponse_WithMultiplePromotions_ShouldPickHighestDiscount()
    {
        var product = new Product { Id = 1, Code = "PROD01", Name = "Producto valido", Price = 100 };
        var promoLow = new Promotion { Name = "PromoLow", DiscountPercentage = 10, Products = [product] };
        var promoHigh = new Promotion { Name = "PromoHigh", DiscountPercentage = 30, Products = [product] };
        var orderProduct = new OrderProduct { Product = product, Quantity = 1 };

        var result = OrderProductResponse.FromDomain(orderProduct, [promoLow, promoHigh]);

        Assert.AreEqual("PromoHigh", result.PromotionApplied);
        Assert.AreEqual(30, result.DiscountPercentage);
    }

    [TestMethod]
    public void Cancel_WithOwnOrder_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.Cancelled;
        _orderServiceMock.Setup(s => s.CancelOrder(1, 1)).Returns(order);

        var result = _controller.Cancel(1);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Cancel_WithOtherClientsOrder_ThrowsForbiddenException()
    {
        _orderServiceMock.Setup(s => s.CancelOrder(1, 1)).Throws(new ForbiddenException("You can only cancel your own orders."));

        Assert.ThrowsException<ForbiddenException>(() => _controller.Cancel(1));
    }

    [TestMethod]
    public void Delay_WithValidOrderId_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.Delayed;

        _orderServiceMock
            .Setup(s => s.UpdateStatus(1, OrderStatus.Delayed, It.IsAny<UserRole>()))
            .Returns(order);

        var result = _controller.UpdateStatus(1, new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Delayed
        });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void UpdateStatus_Cancel_FromDelayed_AsAdmin_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.Cancelled;

        _orderServiceMock
            .Setup(s => s.UpdateStatus(1, OrderStatus.Cancelled, It.IsAny<UserRole>()))
            .Returns(order);

        var result = _controller.UpdateStatus(1, new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Cancelled
        });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetByStatus_WithInvertedDateRange_ThrowsArgumentException()
    {
        _orderServiceMock
            .Setup(s => s.GetByStatus(DateTime.Today.AddDays(1), DateTime.Today, null, null))
            .Throws(new ArgumentException("dateFrom debe ser anterior a dateTo."));

        Assert.ThrowsException<ArgumentException>(() =>
            _controller.GetByStatus(DateTime.Today.AddDays(1), DateTime.Today, null, null));
    }

    [TestMethod]
    public void GetMine_WithInvertedDateRange_ThrowsArgumentException()
    {
        _controller.HttpContext.Items["user"] = GetValidUser();

        _orderServiceMock
            .Setup(s => s.GetByClientId(1, DateTime.Today.AddDays(1), DateTime.Today, null))
            .Throws(new ArgumentException("dateFrom debe ser anterior a dateTo."));

        Assert.ThrowsException<ArgumentException>(() =>
            _controller.GetMine(DateTime.Today.AddDays(1), DateTime.Today, null));
    }

    [TestMethod]
    public void UpdateStatus_ToCancel_AsClient_ReturnsOk()
    {
        var order = GetValidOrder();
        order.Status = OrderStatus.Cancelled;
        _orderServiceMock.Setup(s => s.CancelOrder(1, 1)).Returns(order);

        var result = _controller.Cancel(1);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void DispatcherOrderResponse_FromDomain_WithNullClient_UsesDeletedUserFallback()
    {
        var order = new Order
        {
            OrderNumber = 5,
            ClientId = 99,
            Date = new DateTime(2026, 1, 1),
            Status = OrderStatus.Pending,
            DeliveryType = GetValidDeliveryType(),
            Products =
            [
                new OrderProduct { Quantity = 1, Product = new Product { Code = "PROD01", Name = "Producto 1", Price = 100 } }
            ]
        };

        var result = DispatcherOrderResponse.FromDomain(order, null);

        Assert.AreEqual("Usuario eliminado", result.ClientName);
        Assert.AreEqual(string.Empty, result.ClientSurname);
        Assert.AreEqual(string.Empty, result.ClientEmail);
    }
}
