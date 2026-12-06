using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess.Test;

[TestClass]
public class DeliveryTypeRepositoryTest
{
    private DarkKitchenContext _context = null!;
    private DeliveryTypeRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DarkKitchenContext>()
            .UseSqlite($"DataSource={Guid.NewGuid()};Mode=Memory;Cache=Shared")
            .Options;

        _context = new DarkKitchenContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new DeliveryTypeRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    [TestMethod]
    public void Add_ValidDeliveryType_ReturnsDeliveryTypeWithId()
    {
        var deliveryType = new DeliveryType { Name = "Express", Cost = 150 };

        var result = _repository.Add(deliveryType);

        Assert.AreNotEqual(0, result.Id);
    }

    [TestMethod]
    public void GetById_ExistingId_ReturnsDeliveryType()
    {
        var deliveryType = _repository.Add(new DeliveryType { Name = "Express", Cost = 150 });

        var result = _repository.GetById(deliveryType.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual("Express", result.Name);
    }

    [TestMethod]
    public void GetById_NonExistingId_ReturnsNull()
    {
        var result = _repository.GetById(999);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetAll_ReturnsAllDeliveryTypes()
    {
        _repository.Add(new DeliveryType { Name = "Express", Cost = 150 });
        _repository.Add(new DeliveryType { Name = "Standard", Cost = 50 });

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void Update_ExistingDeliveryType_ReturnsUpdatedDeliveryType()
    {
        var deliveryType = _repository.Add(new DeliveryType { Name = "Express", Cost = 150 });
        deliveryType.Name = "Super Express";
        deliveryType.Cost = 300;

        var result = _repository.Update(deliveryType);

        Assert.AreEqual("Super Express", result.Name);
        Assert.AreEqual(300, result.Cost);
    }

    [TestMethod]
    public void Update_NonExistingDeliveryType_ThrowsKeyNotFoundException()
    {
        var deliveryType = new DeliveryType { Id = 999, Name = "Fantasma", Cost = 0 };

        Assert.ThrowsException<KeyNotFoundException>(() => _repository.Update(deliveryType));
    }

    [TestMethod]
    public void Exists_ExistingId_ReturnsTrue()
    {
        var deliveryType = _repository.Add(new DeliveryType { Name = "Express", Cost = 150 });

        var result = _repository.Exists(deliveryType.Id);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exists_NonExistingId_ReturnsFalse()
    {
        var result = _repository.Exists(999);

        Assert.IsFalse(result);
    }
}
