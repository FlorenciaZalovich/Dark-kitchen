using DarkKitchen.Api.Controllers;
using DarkKitchen.Api.Models.Delivery;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class DeliveryTypeControllerTest
{
    private Mock<IDeliveryTypeService> _serviceMock = null!;
    private DeliveryTypeController _controller = null!;

    private static DeliveryType GetValidDeliveryType() => new()
    {
        Id = 1,
        Name = "Express",
        Cost = 150
    };

    [TestInitialize]
    public void Setup()
    {
        _serviceMock = new Mock<IDeliveryTypeService>(MockBehavior.Strict);
        _controller = new DeliveryTypeController(_serviceMock.Object);
    }

    [TestMethod]
    public void GetAll_ReturnsOkWithList()
    {
        var deliveryTypes = new List<DeliveryType>
        {
            new() { Id = 1, Name = "Express", Cost = 150 },
            new() { Id = 2, Name = "TwentyFourHours", Cost = 100 }
        };
        _serviceMock.Setup(s => s.GetAll()).Returns(deliveryTypes);

        var result = _controller.GetAll();

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetAll_WithNoDeliveryTypes_ReturnsEmptyList()
    {
        _serviceMock.Setup(s => s.GetAll()).Returns([]);

        var result = _controller.GetAll();

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Create_WithValidRequest_Returns201Created()
    {
        var deliveryType = GetValidDeliveryType();
        _serviceMock.Setup(s => s.Create(It.IsAny<DeliveryType>())).Returns(deliveryType);

        var result = _controller.Create(new DeliveryTypeRequest
        {
            Name = "Express",
            Cost = 150
        });

        var created = result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(201, created.StatusCode);
    }

    [TestMethod]
    public void Create_WithEmptyName_ThrowsException()
    {
        _serviceMock.Setup(s => s.Create(It.IsAny<DeliveryType>()))
            .Throws(new ArgumentException("Delivery type name cannot be empty."));

        Assert.ThrowsException<ArgumentException>(() =>
            _controller.Create(new DeliveryTypeRequest { Name = string.Empty, Cost = 150 }));
    }

    [TestMethod]
    public void Create_WithZeroCost_ThrowsException()
    {
        _serviceMock.Setup(s => s.Create(It.IsAny<DeliveryType>()))
            .Throws(new ArgumentException("Delivery type cost must be greater than zero."));

        Assert.ThrowsException<ArgumentException>(() =>
            _controller.Create(new DeliveryTypeRequest { Name = "Express", Cost = 0 }));
    }

    [TestMethod]
    public void Update_WithValidRequest_ReturnsOk()
    {
        var deliveryType = GetValidDeliveryType();
        deliveryType.Name = "Express Updated";
        deliveryType.Cost = 200;
        _serviceMock.Setup(s => s.Update(1, It.IsAny<DeliveryType>())).Returns(deliveryType);

        var result = _controller.Update(1, new DeliveryTypeRequest
        {
            Name = "Express Updated",
            Cost = 200
        });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Update_WithNonExistingId_ThrowsException()
    {
        _serviceMock.Setup(s => s.Update(99, It.IsAny<DeliveryType>()))
            .Throws(new KeyNotFoundException("DeliveryType with id 99 not found."));

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _controller.Update(99, new DeliveryTypeRequest { Name = "Express", Cost = 150 }));
    }

    [TestMethod]
    public void Update_WithEmptyName_ThrowsException()
    {
        _serviceMock.Setup(s => s.Update(1, It.IsAny<DeliveryType>()))
            .Throws(new ArgumentException("Delivery type name cannot be empty."));

        Assert.ThrowsException<ArgumentException>(() =>
            _controller.Update(1, new DeliveryTypeRequest { Name = string.Empty, Cost = 150 }));
    }

    [TestMethod]
    public void Update_WithNegativeCost_ThrowsException()
    {
        _serviceMock.Setup(s => s.Update(1, It.IsAny<DeliveryType>()))
            .Throws(new ArgumentException("Delivery type cost must be greater than zero."));

        Assert.ThrowsException<ArgumentException>(() =>
            _controller.Update(1, new DeliveryTypeRequest { Name = "Express", Cost = -50 }));
    }
}
