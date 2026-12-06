using DarkKitchen.Domain.Entities;
namespace DarkKitchen.Domain.Test;

[TestClass]
public class PromotionTest
{
    [TestMethod]
    public void Promotion_WithEmptyName_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = " "
        });
    }

    [TestMethod]
    public void Promotion_WithNullName_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = null
        });
    }

    [TestMethod]
    public void Promotion_WithWhiteSpaceName_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = " "
        });
    }

    [TestMethod]
    public void Promotion_WithValidName_ShouldCreateSuccessfully()
    {
        var promotion = new Promotion
        {
            Name = "Black Friday"
        };
        Assert.AreEqual("Black Friday", promotion.Name);
    }

    [TestMethod]
    public void Promotion_WithDateToBeforeDateFrom_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 20)
        });
    }

    [TestMethod]
    public void Promotion_WithDateToEqualDateFrom_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 25)
        });
    }

    [TestMethod]
    public void Promotion_WithValidDates_ShouldCreateSuccessfully()
    {
        var promotion = new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30)
        };
        Assert.AreEqual(new DateTime(2026, 1, 25), promotion.DateFrom);
        Assert.AreEqual(new DateTime(2026, 1, 30), promotion.DateTo);
    }

    [TestMethod]
    public void Promotion_WithZeroDiscountPercentage_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 0
        });
    }

    [TestMethod]
    public void Promotion_WithNegativeDiscountPercentage_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = -1
        });
    }

    [TestMethod]
    public void Promotion_WithDiscountPercentageGreaterThan100_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 101
        });
    }

    [TestMethod]
    public void Promotion_WithValidDiscountPercentage_ShouldCreateSuccessfully()
    {
        var promotion = new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 10
        };
        Assert.AreEqual(10, promotion.DiscountPercentage);
    }

    [TestMethod]
    public void Promotion_WithNoProducts_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 10,
            Products = []
        });
    }

    [TestMethod]
    public void Promotion_WithNullProducts_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 10,
            Products = null
        });
    }

    [TestMethod]
    public void Promotion_WithValidProducts_ShouldCreateSuccessfully()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.jpg"],
            Price = 250
        };

        var promotion = new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 10,
            Products = [product]
        };

        Assert.AreEqual(1, promotion.Products.Count);
    }
}
