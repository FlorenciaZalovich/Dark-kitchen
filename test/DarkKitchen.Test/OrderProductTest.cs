using DarkKitchen.Domain.Entities;
namespace DarkKitchen.Domain.Test;

[TestClass]
public class OrderProductTest
{
    private Product GetValidProduct()
    {
        return new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.jpg"],
            Price = 250
        };
    }

    [TestMethod]
    public void OrderProduct_WithZeroQuantity_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new OrderProduct
        {
            Product = GetValidProduct(),
            Quantity = 0
        });
    }

    [TestMethod]
    public void OrderProduct_WithNegativeQuantity_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new OrderProduct
        {
            Product = GetValidProduct(),
            Quantity = -1
        });
    }

    [TestMethod]
    public void OrderProduct_WithValidQuantity_ShouldCreateSuccessfully()
    {
        var orderProduct = new OrderProduct
        {
            Product = GetValidProduct(),
            Quantity = 2
        };
        Assert.AreEqual(2, orderProduct.Quantity);
    }
}
