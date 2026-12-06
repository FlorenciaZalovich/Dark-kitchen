using DarkKitchen.Domain.Entities;
namespace DarkKitchen.Domain.Test;

[TestClass]
public class ProductTest
{
    [TestMethod]
    public void Product_WithEmptyCode_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = " "
        });
    }

    [TestMethod]
    public void Product_WithCodeShorterThan5Characters_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "AB1"
        });
    }

    [TestMethod]
    public void Product_WithCodeLongerThan20Characters_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "ABCDEFGHIJK12345678901"
        });
    }

    [TestMethod]
    public void Product_WithValidCode_ShouldCreateSuccessfully()
    {
        var product = new Product { Code = "PROD1" };
        Assert.AreEqual("PROD1", product.Code);
    }

    [TestMethod]
    public void Product_WithEmptyName_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = " "
        });
    }

    [TestMethod]
    public void Product_WithNameShorterThan10Characters_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Short"
        });
    }

    [TestMethod]
    public void Product_WithNameLongerThan50Characters_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Este nombre es demasiado largo para ser un nombre valido de producto"
        });
    }

    [TestMethod]
    public void Product_WithValidName_ShouldCreateSuccessfully()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica"
        };
        Assert.AreEqual("Hamburguesa clasica", product.Name);
    }

    [TestMethod]
    public void Product_WithEmptyDescription_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = " "
        });
    }

    [TestMethod]
    public void Product_WithDescriptionShorterThan20Characters_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Muy corta"
        });
    }

    [TestMethod]
    public void Product_WithDescriptionLongerThan500Characters_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = new string('a', 501)
        });
    }

    [TestMethod]
    public void Product_WithValidDescription_ShouldCreateSuccessfully()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas"
        };
        Assert.AreEqual("Hamburguesa con queso cheddar y papas fritas", product.Description);
    }

    [TestMethod]
    public void Product_WithValidCommercialLine_ShouldCreateSuccessfully()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers
        };
        Assert.AreEqual(CommercialLine.ComboBurgers, product.CommercialLine);
    }

    [TestMethod]
    public void Product_WithValidCategory_ShouldCreateSuccessfully()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos
        };
        Assert.AreEqual(Category.Fritos, product.Category);
    }

    [TestMethod]
    public void Product_WhenCreated_ShouldBeActiveByDefault()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos
        };
        Assert.IsTrue(product.IsActive);
    }

    [TestMethod]
    public void Product_WhenSetInactive_ShouldBeInactive()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            IsActive = false
        };
        Assert.IsFalse(product.IsActive);
    }

    [TestMethod]
    public void Product_WithNoPhotos_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = []
        });
    }

    [TestMethod]
    public void Product_WithMoreThan3Photos_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.jpg", "foto2.jpg", "foto3.jpg", "foto4.jpg"]
        });
    }

    [TestMethod]
    public void Product_WithNonJpgPhoto_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.png"]
        });
    }

    [TestMethod]
    public void Product_WithValidPhotos_ShouldCreateSuccessfully()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.jpg"]
        };
        Assert.AreEqual(1, product.Photos.Count);
    }

    [TestMethod]
    public void Product_WithNegativePrice_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.jpg"],
            Price = -1
        });
    }

    [TestMethod]
    public void Product_WithZeroPrice_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.jpg"],
            Price = 0
        });
    }

    [TestMethod]
    public void Product_WithValidPrice_ShouldCreateSuccessfully()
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
        Assert.AreEqual(250, product.Price);
    }
}
