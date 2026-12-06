using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess.Test;

[TestClass]
public class OrderRepositoryTest
{
    private DarkKitchenContext _context = null!;
    private OrderRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DarkKitchenContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new DarkKitchenContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new OrderRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    [TestMethod]
    public void Add_ValidOrder_ReturnsOrderWithId()
    {
        var order = BuildOrder(clientId: 1);

        var result = _repository.Add(order);

        Assert.AreNotEqual(0, result.Id);
    }

    [TestMethod]
    public void GetById_ExistingOrder_ReturnsOrderWithProducts()
    {
        var order = BuildOrder(clientId: 1);
        _repository.Add(order);

        var result = _repository.GetById(order.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Products.Count);
    }

    [TestMethod]
    public void GetById_NonExistingOrder_ReturnsNull()
    {
        var result = _repository.GetById(999);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void Update_ExistingOrder_UpdatesStatus()
    {
        var order = BuildOrder(clientId: 1);
        _repository.Add(order);
        order.Prepare();

        var result = _repository.Update(order);

        Assert.AreEqual(OrderStatus.Prepared, result.Status);
    }

    [TestMethod]
    public void Delete_ExistingOrder_RemovesOrder()
    {
        var order = BuildOrder(clientId: 1);
        _repository.Add(order);

        _repository.Delete(order.Id);

        Assert.IsNull(_repository.GetById(order.Id));
    }

    [TestMethod]
    public void Exists_ExistingOrder_ReturnsTrue()
    {
        var order = BuildOrder(clientId: 1);
        _repository.Add(order);

        Assert.IsTrue(_repository.Exists(order.Id));
    }

    [TestMethod]
    public void Exists_NonExistingOrder_ReturnsFalse()
    {
        Assert.IsFalse(_repository.Exists(999));
    }

    [TestMethod]
    public void GetByClientId_ReturnsOnlyClientOrders()
    {
        _repository.Add(BuildOrder(clientId: 1));
        _repository.Add(BuildOrder(clientId: 2));

        var result = _repository.GetByClientId(1, null, null, null);

        Assert.AreEqual(1, result.Count());
        Assert.IsTrue(result.All(o => o.ClientId == 1));
    }

    [TestMethod]
    public void GetByClientId_FilterByDateRange_ReturnsMatchingOrders()
    {
        _repository.Add(BuildOrder(clientId: 1, date: DateTime.Today.AddDays(-10)));
        _repository.Add(BuildOrder(clientId: 1, date: DateTime.Today));

        var result = _repository.GetByClientId(1,
            DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetByClientId_FilterByStatus_ReturnsMatchingOrders()
    {
        var pendingOrder = BuildOrder(clientId: 1);
        var preparedOrder = BuildOrder(clientId: 1);
        _repository.Add(pendingOrder);
        preparedOrder.Prepare();
        _repository.Add(preparedOrder);

        var result = _repository.GetByClientId(1, null, null, OrderStatus.Pending);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual(OrderStatus.Pending, result.First().Status);
    }

    [TestMethod]
    public void GetByStatus_FilterByStatus_ReturnsMatchingOrders()
    {
        _repository.Add(BuildOrder(clientId: 1));
        var preparedOrder = BuildOrder(clientId: 2);
        preparedOrder.Prepare();
        _repository.Add(preparedOrder);

        var result = _repository.GetByStatus(OrderStatus.Pending,
            DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), null);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual(OrderStatus.Pending, result.First().Status);
    }

    [TestMethod]
    public void GetByStatus_FilterByAddress_ReturnsMatchingOrders()
    {
        _repository.Add(BuildOrder(clientId: 1, street: "18 de Julio"));
        _repository.Add(BuildOrder(clientId: 2, street: "Av. Italia"));

        var result = _repository.GetByStatus(null,
            DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), "18 de Julio");

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual("18 de Julio", result.First().Address.Street);
    }

    [TestMethod]
    public void GetTopProducts_ReturnsTopByQuantity()
    {
        var product1 = SeedProduct("PROD001XX");
        var product2 = SeedProduct("PROD002XX");

        _repository.Add(BuildOrder(clientId: 1, product: product1, quantity: 5));
        _repository.Add(BuildOrder(clientId: 2, product: product2, quantity: 2));

        var result = _repository.GetTopProducts(
            DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), 5).ToList();

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(product1.Id, result.First().Product.Id);
        Assert.AreEqual(5, result.First().Quantity);
    }

    [TestMethod]
    public void GetTopProducts_OutsideDateRange_ReturnsEmpty()
    {
        var product = SeedProduct("PROD001XX");
        _repository.Add(BuildOrder(clientId: 1, product: product,
            date: DateTime.Today.AddDays(-10)));

        var result = _repository.GetTopProducts(
            DateTime.Today.AddDays(-1), DateTime.Today.AddDays(1), 5);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetSalesGroupedByDate_GroupsByMonth()
    {
        _repository.Add(BuildOrder(clientId: 1, date: new DateTime(2026, 1, 10)));
        _repository.Add(BuildOrder(clientId: 2, date: new DateTime(2026, 1, 20)));
        _repository.Add(BuildOrder(clientId: 3, date: new DateTime(2026, 2, 5)));

        var result = _repository.GetSalesGroupedByDate(
            new DateTime(2026, 1, 1), new DateTime(2026, 2, 28)).ToList();

        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(new DateTime(2026, 1, 1), result.First().Date);
    }

    private DeliveryType SeedDeliveryType()
    {
        var deliveryType = new DeliveryType
        {
            Name = "Express",
            Cost = 150
        };
        _context.DeliveryTypes.Add(deliveryType);
        _context.SaveChanges();
        return deliveryType;
    }

    private Product SeedProduct(string code)
    {
        var product = new Product
        {
            Code = code,
            Name = "Producto de prueba",
            Description = "Descripcion del producto de prueba larga",
            CommercialLine = CommercialLine.MinutasClasicas,
            Category = Category.Parrilla,
            Photos = ["photo1.jpg"],
            Price = 100,
            IsActive = true
        };
        _context.Products.Add(product);
        _context.SaveChanges();
        return product;
    }

    private Order BuildOrder(int clientId, Product? product = null,
        DateTime? date = null, string street = "18 de Julio",
        int quantity = 1)
    {
        var seededProduct = product ?? SeedProduct($"PROD{Guid.NewGuid().ToString()[..8]}");
        var deliveryType = SeedDeliveryType();

        return new Order
        {
            ClientId = clientId,
            DeliveryTypeId = deliveryType.Id,
            DeliveryType = deliveryType,
            Address = new Address { Street = street, DoorNumber = "1234" },
            Date = date ?? DateTime.Today,
            Products = [new OrderProduct { Product = seededProduct, Quantity = quantity }]
        };
    }
}
