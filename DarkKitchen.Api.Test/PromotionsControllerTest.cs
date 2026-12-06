using DarkKitchen.Api.Controllers;
using DarkKitchen.Api.Models.Promotion;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class PromotionsControllerTest
{
    private Mock<IPromotionService> _promotionServiceMock = null!;
    private PromotionsController _controller = null!;

    private static User GetValidUser() => new()
    {
        Id = 1,
        Name = "Admin",
        Surname = "User",
        Email = "admin@test.com",
        Password = "Pass@19283746A!",
        Phone = "+59891234567"
    };

    private static Promotion GetValidPromotion() => new()
    {
        Id = 1,
        Name = "Black Friday",
        DateFrom = new DateTime(2026, 1, 25),
        DateTo = new DateTime(2026, 1, 30),
        DiscountPercentage = 10,
        Products =
        [
            new Product
            {
                Id = 1,
                Code = "PROD01",
                Name = "Hamburguesa clasica",
                Description = "Hamburguesa con queso cheddar y papas",
                CommercialLine = CommercialLine.ComboBurgers,
                Category = Category.Fritos,
                Photos = ["foto1.jpg"],
                Price = 250
            }

        ]
    };

    [TestInitialize]
    public void Setup()
    {
        _promotionServiceMock = new Mock<IPromotionService>(MockBehavior.Strict);
        _controller = new PromotionsController(_promotionServiceMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Items["user"] = GetValidUser();
    }

    [TestMethod]
    public void GetActive_WithValidFilters_ReturnsOk()
    {
        var promotions = new List<Promotion> { GetValidPromotion() };
        _promotionServiceMock
            .Setup(s => s.GetActive(It.IsAny<DateTime>(), null, null))
            .Returns(promotions);

        var result = _controller.GetActive(DateTime.Now, null, null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetActive_WithNoPromotions_ReturnsOkWithEmptyList()
    {
        _promotionServiceMock
            .Setup(s => s.GetActive(It.IsAny<DateTime>(), null, null))
            .Returns([]);

        var result = _controller.GetActive(DateTime.Now, null, null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Create_WithValidPromotion_Returns201Created()
    {
        var promotion = GetValidPromotion();
        _promotionServiceMock
            .Setup(s => s.Create(It.IsAny<Promotion>(), It.IsAny<List<int>>(), It.IsAny<string>()))
            .Returns(promotion);

        var result = _controller.Create(new PromotionRequest
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 10
        });

        var created = result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(201, created.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Create_WithDuplicatePromotion_ThrowsInvalidOperationException()
    {
        _promotionServiceMock
            .Setup(s => s.Create(It.IsAny<Promotion>(), It.IsAny<List<int>>(), It.IsAny<string>()))
            .Throws(new InvalidOperationException("Promotion already exists"));

        _controller.Create(new PromotionRequest
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 10,
            ProductIds = [1]
        });
    }

    [TestMethod]
    public void Update_WithValidPromotion_ReturnsOk()
    {
        var promotion = GetValidPromotion();
        _promotionServiceMock
            .Setup(s => s.Update(1, It.IsAny<Promotion>(), It.IsAny<List<int>>(), It.IsAny<string>()))
            .Returns(promotion);

        var result = _controller.Update(1, new PromotionRequest
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 10,
            ProductIds = [1]
        });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void AddProduct_WithValidIds_ReturnsOk()
    {
        var promotion = GetValidPromotion();
        _promotionServiceMock
            .Setup(s => s.AddProduct(1, 1, It.IsAny<string>()))
            .Returns(promotion);

        var result = _controller.AddProduct(1, new ProductInPromotionRequest { ProductId = 1 });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void RemoveProduct_WithValidIds_ReturnsOk()
    {
        var promotion = GetValidPromotion();
        _promotionServiceMock
            .Setup(s => s.RemoveProduct(1, 1, It.IsAny<string>()))
            .Returns(promotion);

        var result = _controller.RemoveProduct(1, new ProductInPromotionRequest { ProductId = 1 });

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void RemoveProduct_WithNonExistingPromotion_ThrowsKeyNotFoundException()
    {
        _promotionServiceMock
            .Setup(s => s.RemoveProduct(999, 1, It.IsAny<string>()))
            .Throws(new KeyNotFoundException("Promoción no encontrada"));

        _controller.RemoveProduct(999, new ProductInPromotionRequest { ProductId = 1 });
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void AddProduct_WithNonExistingProduct_ThrowsKeyNotFoundException()
    {
        _promotionServiceMock
            .Setup(s => s.AddProduct(1, 999, It.IsAny<string>()))
            .Throws(new KeyNotFoundException("Producto no encontrado"));

        _controller.AddProduct(1, new ProductInPromotionRequest { ProductId = 999 });
    }

    [TestMethod]
    public void GetById_WithExistingId_ReturnsOk()
    {
        var promotion = GetValidPromotion();
        _promotionServiceMock.Setup(s => s.GetById(1)).Returns(promotion);

        var result = _controller.GetById(1);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetById_WithExistingId_ReturnsPromotionResponseWithId()
    {
        var promotion = GetValidPromotion();
        _promotionServiceMock.Setup(s => s.GetById(1)).Returns(promotion);

        var result = _controller.GetById(1);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        var response = ok.Value as PromotionResponse;
        Assert.IsNotNull(response);
        Assert.AreEqual(promotion.Id, response.Id);
        Assert.AreEqual(promotion.Name, response.Name);
        Assert.AreEqual(promotion.DiscountPercentage, response.DiscountPercentage);
        Assert.AreEqual(promotion.DateFrom, response.DateFrom);
        Assert.AreEqual(promotion.DateTo, response.DateTo);
        var expectedProducts = promotion.Products.Select(p => new { p.Code, p.Name }).ToList();
        var actualProducts = response.Products.Select(p => new { p.Code, p.Name }).ToList();
        CollectionAssert.AreEqual(expectedProducts, actualProducts);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void GetById_WithNonExistingId_ThrowsKeyNotFoundException()
    {
        _promotionServiceMock
            .Setup(s => s.GetById(999))
            .Throws(new KeyNotFoundException("Promoción no encontrada"));

        _controller.GetById(999);
    }

    [TestMethod]
    public void Delete_WithExistingId_ReturnsNoContent()
    {
        _promotionServiceMock.Setup(s => s.Delete(1, It.IsAny<string>()));

        var result = _controller.Delete(1);

        var noContent = result as NoContentResult;
        Assert.IsNotNull(noContent);
        Assert.AreEqual(204, noContent.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Delete_WithNonExistingId_ThrowsKeyNotFoundException()
    {
        _promotionServiceMock
            .Setup(s => s.Delete(999, It.IsAny<string>()))
            .Throws(new KeyNotFoundException("Promoción no encontrada"));

        _controller.Delete(999);
    }

    [TestMethod]
    public void GetActive_WithNullDate_UsesCurrentDateAndReturnsOk()
    {
        var promotions = new List<Promotion> { GetValidPromotion() };
        _promotionServiceMock
            .Setup(s => s.GetActive(null, null, null))
            .Returns(promotions);

        var result = _controller.GetActive(null, null, null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }
}
