using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;
using Moq;

[TestClass]
public class PromotionServiceTest
{
    private Mock<IPromotionRepository> _promotionRepositoryMock = null!;
    private Mock<IProductRepository> _productRepositoryMock = null!;
    private PromotionService _promotionService = null!;

    private static Promotion GetValidPromotion() => new()
    {
        Name = "Black Friday",
        DateFrom = new DateTime(2026, 1, 25),
        DateTo = new DateTime(2026, 1, 30),
        DiscountPercentage = 10,
        Products =
        [
            new Product
            {
                Code = "PROD1",
                Name = "Hamburguesa clasica",
                Description = "Hamburguesa con queso cheddar y papas fritas",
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
        _promotionRepositoryMock = new Mock<IPromotionRepository>(MockBehavior.Strict);
        _productRepositoryMock = new Mock<IProductRepository>(MockBehavior.Strict);
        var auditLogObserver = new AuditLogObserver(new Mock<IAuditLogService>().Object);
        _promotionService = new PromotionService(_promotionRepositoryMock.Object, _productRepositoryMock.Object, auditLogObserver);
    }

    [TestMethod]
    public void Create_WithValidPromotion_ShouldReturnPromotion()
    {
        var promotion = GetValidPromotion();
        _promotionRepositoryMock.Setup(r => r.Add(promotion)).Returns(promotion);
        _promotionRepositoryMock
            .Setup(r => r.GetActiveForProducts(It.IsAny<DateTime>(), It.IsAny<IEnumerable<int>>()))
            .Returns([]);
        _productRepositoryMock
            .Setup(r => r.GetById(It.IsAny<int>()))
            .Returns(promotion.Products.First());

        var result = _promotionService.Create(promotion, [1], "admin@test.com");

        Assert.AreEqual(promotion, result);
    }

    [TestMethod]
    public void Create_WithNonExistingProduct_ShouldThrowException()
    {
        var promotion = GetValidPromotion();
        _productRepositoryMock
            .Setup(r => r.GetById(It.IsAny<int>()))
            .Returns((Product)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _promotionService.Create(promotion, [1], "admin@test.com"));
    }

    [TestMethod]
    public void Create_WithProductAlreadyInPromotion_ShouldThrowException()
    {
        var promotion = GetValidPromotion();
        _promotionRepositoryMock
            .Setup(r => r.GetActiveForProducts(It.IsAny<DateTime>(), It.IsAny<IEnumerable<int>>()))
            .Returns([promotion]);
        _productRepositoryMock
            .Setup(r => r.GetById(It.IsAny<int>()))
            .Returns(promotion.Products.First());

        Assert.ThrowsException<InvalidOperationException>(() =>
            _promotionService.Create(promotion, [1], "admin@test.com"));
    }

    [TestMethod]
    public void Update_WithValidPromotion_ShouldReturnUpdatedPromotion()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 1;
        _promotionRepositoryMock.Setup(r => r.GetById(1)).Returns(promotion);
        _promotionRepositoryMock.Setup(r => r.Update(promotion)).Returns(promotion);
        _promotionRepositoryMock
            .Setup(r => r.GetActiveForProducts(It.IsAny<DateTime>(), It.IsAny<IEnumerable<int>>()))
            .Returns([]);
        _productRepositoryMock
            .Setup(r => r.GetById(It.IsAny<int>()))
            .Returns(promotion.Products.First());

        var result = _promotionService.Update(1, promotion, [1], "admin@test.com");

        Assert.AreEqual(promotion, result);
    }

    [TestMethod]
    public void Update_WithNonExistingPromotion_ShouldThrowException()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 99;
        _promotionRepositoryMock.Setup(r => r.GetById(99)).Returns((Promotion)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _promotionService.Update(99, promotion, [1], "admin@test.com"));
    }

    [TestMethod]
    public void AddProduct_WithNonExistingPromotion_ShouldThrowException()
    {
        _promotionRepositoryMock.Setup(r => r.GetById(99)).Returns((Promotion)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _promotionService.AddProduct(99, 1, "admin@test.com"));
    }

    [TestMethod]
    public void AddProduct_WithNonExistingProduct_ShouldThrowException()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 1;
        _promotionRepositoryMock.Setup(r => r.GetById(1)).Returns(promotion);
        _productRepositoryMock.Setup(r => r.GetById(99)).Returns((Product)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _promotionService.AddProduct(1, 99, "admin@test.com"));
    }

    [TestMethod]
    public void AddProduct_WithProductAlreadyInPromotion_ShouldThrowException()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 1;
        var product = promotion.Products.First();
        product.Id = 1;
        _promotionRepositoryMock.Setup(r => r.GetById(1)).Returns(promotion);
        _productRepositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _promotionRepositoryMock
            .Setup(r => r.GetActiveForProducts(It.IsAny<DateTime>(), It.IsAny<IEnumerable<int>>()))
            .Returns([promotion]);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _promotionService.AddProduct(1, 1, "admin@test.com"));
    }

    [TestMethod]
    public void AddProduct_WithValidData_ShouldReturnUpdatedPromotion()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 1;
        var product = new Product
        {
            Id = 2,
            Code = "PROD2",
            Name = "Papas fritas clasicas",
            Description = "Papas fritas con sal y pimienta",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto2.jpg"],
            Price = 150
        };
        _promotionRepositoryMock.Setup(r => r.GetById(1)).Returns(promotion);
        _productRepositoryMock.Setup(r => r.GetById(2)).Returns(product);
        _promotionRepositoryMock
            .Setup(r => r.GetActiveForProducts(It.IsAny<DateTime>(), It.IsAny<IEnumerable<int>>()))
            .Returns([]);
        _promotionRepositoryMock.Setup(r => r.AddProduct(1, product)).Returns(promotion);

        var result = _promotionService.AddProduct(1, 2, "admin@test.com");

        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void RemoveProduct_WithValidData_ShouldReturnUpdatedPromotion()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 1;
        var product = promotion.Products.First();
        product.Id = 1;
        _promotionRepositoryMock.Setup(r => r.GetById(1)).Returns(promotion);
        _productRepositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _promotionRepositoryMock.Setup(r => r.RemoveProduct(1, product)).Returns(promotion);

        var result = _promotionService.RemoveProduct(1, 1, "admin@test.com");

        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void RemoveProduct_WithNonExistingPromotion_ShouldThrowException()
    {
        _promotionRepositoryMock.Setup(r => r.GetById(99)).Returns((Promotion)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _promotionService.RemoveProduct(99, 1, "admin@test.com"));
    }

    [TestMethod]
    public void RemoveProduct_WithNonExistingProduct_ShouldThrowException()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 1;
        _promotionRepositoryMock.Setup(r => r.GetById(1)).Returns(promotion);
        _productRepositoryMock.Setup(r => r.GetById(99)).Returns((Product)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _promotionService.RemoveProduct(1, 99, "admin@test.com"));
    }

    [TestMethod]
    public void GetActive_WithNoFilters_ShouldReturnActivePromotions()
    {
        var date = DateTime.Now;
        var promotions = new List<Promotion> { GetValidPromotion() };
        _promotionRepositoryMock.Setup(r => r.GetActive(It.IsAny<DateTime>(), null, null)).Returns(promotions);

        var result = _promotionService.GetActive(date, null, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetActive_WithDateFilter_ShouldReturnFilteredPromotions()
    {
        var date = new DateTime(2026, 1, 27);
        var promotions = new List<Promotion> { GetValidPromotion() };
        _promotionRepositoryMock.Setup(r => r.GetActive(date, null, null)).Returns(promotions);

        var result = _promotionService.GetActive(date, null, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetActive_WithNoResults_ShouldReturnEmptyList()
    {
        var date = DateTime.Now;
        _promotionRepositoryMock.Setup(r => r.GetActive(It.IsAny<DateTime>(), null, null)).Returns([]);

        var result = _promotionService.GetActive(date, null, null);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetActive_WithNullDate_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            _promotionService.GetActive(null, null, null));
    }

    [TestMethod]
    public void GetById_WithExistingPromotion_ShouldReturnPromotion()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 1;
        _promotionRepositoryMock.Setup(r => r.GetById(1)).Returns(promotion);

        var result = _promotionService.GetById(1);

        Assert.AreEqual(promotion, result);
    }

    [TestMethod]
    public void GetById_WithNonExistingPromotion_ShouldThrowException()
    {
        _promotionRepositoryMock.Setup(r => r.GetById(99)).Returns((Promotion)null!);

        Assert.ThrowsException<KeyNotFoundException>(() => _promotionService.GetById(99));
    }

    [TestMethod]
    public void Delete_WithExistingPromotion_ShouldCallDelete()
    {
        var promotion = GetValidPromotion();
        promotion.Id = 1;
        _promotionRepositoryMock.Setup(r => r.GetById(1)).Returns(promotion);
        _promotionRepositoryMock.Setup(r => r.Delete(1));

        _promotionService.Delete(1, "admin@test.com");

        _promotionRepositoryMock.Verify(r => r.Delete(1), Times.Once);
    }

    [TestMethod]
    public void Delete_WithNonExistingPromotion_ShouldThrowException()
    {
        _promotionRepositoryMock.Setup(r => r.GetById(99)).Returns((Promotion)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _promotionService.Delete(99, "admin@test.com"));
    }
}
