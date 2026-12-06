using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Domain.Test;

[TestClass]
public class DeliveryTypeTest
{
    [TestMethod]
    public void DeliveryType_WithValidData_ShouldSetProperties()
    {
        var deliveryType = new DeliveryType
        {
            Id = 1,
            Name = "Express",
            Cost = 150
        };

        Assert.AreEqual(1, deliveryType.Id);
        Assert.AreEqual("Express", deliveryType.Name);
        Assert.AreEqual(150, deliveryType.Cost);
    }

    [TestMethod]
    public void DeliveryType_CostCanBeUpdated()
    {
        var deliveryType = new DeliveryType
        {
            Name = "Express",
            Cost = 150
        };

        deliveryType.Cost = 250;

        Assert.AreEqual(250, deliveryType.Cost);
    }

    [TestMethod]
    public void DeliveryType_NameCanBeUpdated()
    {
        var deliveryType = new DeliveryType
        {
            Name = "Express",
            Cost = 150
        };

        deliveryType.Name = "Express Updated";

        Assert.AreEqual("Express Updated", deliveryType.Name);
    }
}
