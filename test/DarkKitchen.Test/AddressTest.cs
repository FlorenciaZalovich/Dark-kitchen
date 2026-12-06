using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Domain.Test;

[TestClass]
public class AddressTest
{
    [TestMethod]
    public void Address_WithValidData_CreatesSuccessfully()
    {
        var address = new Address
        {
            Street = "18 de Julio",
            DoorNumber = "1234",
            Apartment = "301"
        };

        Assert.AreEqual("18 de Julio", address.Street);
        Assert.AreEqual("1234", address.DoorNumber);
        Assert.AreEqual("301", address.Apartment);
    }

    [TestMethod]
    public void Address_WithEmptyStreet_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Address { Street = string.Empty });
    }

    [TestMethod]
    public void Address_WithNullStreet_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Address { Street = null! });
    }

    [TestMethod]
    public void Address_WithEmptyDoorNumber_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Address { DoorNumber = string.Empty });
    }

    [TestMethod]
    public void Address_WithNullDoorNumber_ThrowsArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new Address { DoorNumber = null! });
    }

    [TestMethod]
    public void Address_WithoutApartment_CreatesSuccessfully()
    {
        var address = new Address
        {
            Street = "Av. Italia",
            DoorNumber = "4567"
        };

        Assert.IsNull(address.Apartment);
    }
}
