using DarkKitchen.Api.Controllers;
using DarkKitchen.Api.Models.Products;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class ProductsControllerTest
{
    private Mock<IProductService> _productServiceMock = null!;
    private ProductsController _controller = null!;

    private static User GetValidUser() => new()
    {
        Id = 1,
        Name = "Admin",
        Surname = "User",
        Email = "admin@test.com",
        Password = "Pass@19283746A!",
        Phone = "+59891234567"
    };

    private static Product GetValidProduct() => new()
    {
        Id = 1,
        Code = "PROD001",
        Name = "Hamburguesa clasica",
        Description = "Hamburguesa con queso cheddar y papas fritas",
        CommercialLine = CommercialLine.ComboBurgers,
        Category = Category.Fritos,
        Photos = ["foto1.jpg"],
        Price = 250
    };

    private static ProductRequest GetValidProductRequestDto() => new()
    {
        Code = "PROD001",
        Name = "Hamburguesa clasica",
        Description = "Hamburguesa con queso cheddar y papas fritas",
        CommercialLine = CommercialLine.ComboBurgers,
        Category = Category.Fritos,
        Photos = ["foto1.jpg"],
        Price = 250,
        IsActive = true
    };

    [TestInitialize]
    public void Setup()
    {
        _productServiceMock = new Mock<IProductService>(MockBehavior.Strict);
        _controller = new ProductsController(_productServiceMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Items["user"] = GetValidUser();
    }

    [TestMethod]
    public void GetAll_WithNoFilters_ReturnsOk()
    {
        var products = new List<Product> { GetValidProduct() };
        _productServiceMock.Setup(s => s.GetAll(null, null, null)).Returns(products);

        var result = _controller.GetAll(null, null, null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
    }

    [TestMethod]
    public void GetAll_WithNoFilters_ReturnsExpandedProductResponses()
    {
        var products = new List<Product> { GetValidProduct() };
        _productServiceMock.Setup(s => s.GetAll(null, null, null)).Returns(products);

        var result = _controller.GetAll(null, null, null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        var responses = ok.Value as IEnumerable<ProductResponse>;
        Assert.IsNotNull(responses);
        var response = responses.Single();
        var product = products.Single();
        Assert.AreEqual(product.Id, response.Id);
        Assert.AreEqual(product.Code, response.Code);
        Assert.AreEqual(product.Name, response.Name);
        Assert.AreEqual(product.Description, response.Description);
        Assert.AreEqual(product.Price, response.Price);
        Assert.AreEqual(product.CommercialLine.ToString(), response.CommercialLine);
        Assert.AreEqual(product.Category.ToString(), response.Category);
        CollectionAssert.AreEqual(product.Photos, response.Photos);
        Assert.AreEqual(product.IsActive, response.IsActive);
    }

    [TestMethod]
    public void GetAll_WithNameFilter_ReturnsOk()
    {
        var products = new List<Product> { GetValidProduct() };
        _productServiceMock.Setup(s => s.GetAll("Hamburguesa clasica", null, null)).Returns(products);

        var result = _controller.GetAll("Hamburguesa clasica", null, null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
    }

    [TestMethod]
    public void Create_WithValidDto_Returns201Created()
    {
        var product = GetValidProduct();
        _productServiceMock
            .Setup(s => s.Create(It.IsAny<Product>(), It.IsAny<string>()))
            .Returns(product);

        var result = _controller.Create(GetValidProductRequestDto());

        var created = result as CreatedResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(201, created.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Create_WithDuplicateCode_ThrowsInvalidOperationException()
    {
        _productServiceMock
            .Setup(s => s.Create(It.IsAny<Product>(), It.IsAny<string>()))
            .Throws(new InvalidOperationException("Ya existe un producto con ese código"));

        _controller.Create(GetValidProductRequestDto());
    }

    [TestMethod]
    public void Update_WithValidDto_ReturnsOk()
    {
        var product = GetValidProduct();
        _productServiceMock
            .Setup(s => s.Update(1, It.IsAny<Product>(), It.IsAny<string>()))
            .Returns(product);

        var result = _controller.Update(1, GetValidProductRequestDto());

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Update_WithNonExistingProduct_ThrowsKeyNotFoundException()
    {
        _productServiceMock
            .Setup(s => s.Update(1, It.IsAny<Product>(), It.IsAny<string>()))
            .Throws(new KeyNotFoundException("Producto no encontrado"));

        _controller.Update(1, GetValidProductRequestDto());
    }

    [TestMethod]
    public void Delete_WithExistingProduct_ReturnsNoContent()
    {
        _productServiceMock.Setup(s => s.Delete(1, It.IsAny<string>()));

        var result = _controller.Delete(1);

        var noContent = result as NoContentResult;
        Assert.IsNotNull(noContent);
        Assert.AreEqual(204, noContent.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Delete_WithNonExistingProduct_ThrowsKeyNotFoundException()
    {
        _productServiceMock
            .Setup(s => s.Delete(999, It.IsAny<string>()))
            .Throws(new KeyNotFoundException("Producto no encontrado"));

        _controller.Delete(999);
    }
}
