using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;
using Moq;

[TestClass]
public class DeliveryTypeServiceTest
{
    private Mock<IDeliveryTypeRepository> _repositoryMock = null!;
    private DeliveryTypeService _service = null!;

    private static DeliveryType GetValidDeliveryType() => new()
    {
        Id = 1,
        Name = "Express",
        Cost = 150
    };

    [TestInitialize]
    public void Setup()
    {
        _repositoryMock = new Mock<IDeliveryTypeRepository>(MockBehavior.Strict);
        _service = new DeliveryTypeService(_repositoryMock.Object);
    }

    [TestMethod]
    public void Create_WithValidDeliveryType_ShouldReturnDeliveryType()
    {
        var deliveryType = GetValidDeliveryType();
        _repositoryMock.Setup(r => r.Add(deliveryType)).Returns(deliveryType);

        var result = _service.Create(deliveryType);

        Assert.AreEqual(deliveryType, result);
    }

    [TestMethod]
    public void Create_WithEmptyName_ShouldThrowException()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Name = string.Empty;

        Assert.ThrowsException<ArgumentException>(() => _service.Create(deliveryType));
    }

    [TestMethod]
    public void Create_WithWhitespaceName_ShouldThrowException()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Name = string.Empty;

        Assert.ThrowsException<ArgumentException>(() => _service.Create(deliveryType));
    }

    [TestMethod]
    public void Create_WithZeroCost_ShouldThrowException()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Cost = 0;

        Assert.ThrowsException<ArgumentException>(() => _service.Create(deliveryType));
    }

    [TestMethod]
    public void Create_WithNegativeCost_ShouldThrowException()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Cost = -10;

        Assert.ThrowsException<ArgumentException>(() => _service.Create(deliveryType));
    }

    [TestMethod]
    public void Update_WithValidDeliveryType_ShouldReturnUpdatedDeliveryType()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Name = "Express Updated";
        deliveryType.Cost = 200;
        _repositoryMock.Setup(r => r.Exists(1)).Returns(true);
        _repositoryMock.Setup(r => r.Update(deliveryType)).Returns(deliveryType);

        var result = _service.Update(1, deliveryType);

        Assert.AreEqual(deliveryType, result);
    }

    [TestMethod]
    public void Update_WithNonExistingId_ShouldThrowException()
    {
        var deliveryType = GetValidDeliveryType();
        _repositoryMock.Setup(r => r.Exists(99)).Returns(false);

        Assert.ThrowsException<KeyNotFoundException>(() => _service.Update(99, deliveryType));
    }

    [TestMethod]
    public void Update_WithEmptyName_ShouldThrowException()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Name = " ";
        _repositoryMock.Setup(r => r.Exists(1)).Returns(true);

        Assert.ThrowsException<ArgumentException>(() => _service.Update(1, deliveryType));
    }

    [TestMethod]
    public void Update_WithZeroCost_ShouldThrowException()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Cost = 0;
        _repositoryMock.Setup(r => r.Exists(1)).Returns(true);

        Assert.ThrowsException<ArgumentException>(() => _service.Update(1, deliveryType));
    }

    [TestMethod]
    public void Update_WithNegativeCost_ShouldThrowException()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Cost = -50;
        _repositoryMock.Setup(r => r.Exists(1)).Returns(true);

        Assert.ThrowsException<ArgumentException>(() => _service.Update(1, deliveryType));
    }

    [TestMethod]
    public void GetAll_ShouldReturnAllDeliveryTypes()
    {
        var deliveryTypes = new List<DeliveryType>
        {
            new() { Id = 1, Name = "Express", Cost = 150 },
            new() { Id = 2, Name = "TwentyFourHours", Cost = 100 }
        };
        _repositoryMock.Setup(r => r.GetAll()).Returns(deliveryTypes);

        var result = _service.GetAll();

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void GetAll_WithNoDeliveryTypes_ShouldReturnEmptyList()
    {
        _repositoryMock.Setup(r => r.GetAll()).Returns([]);

        var result = _service.GetAll();

        Assert.AreEqual(0, result.Count());
    }
}
