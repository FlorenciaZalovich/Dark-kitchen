using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess.Test;

[TestClass]
public class PromotionRepositoryTest
{
    private DarkKitchenContext _context = null!;
    private PromotionRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DarkKitchenContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new DarkKitchenContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new PromotionRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    [TestMethod]
    public void Add_ValidPromotion_ReturnsPromotionWithId()
    {
        var product = SeedProduct("PROD001XX");
        var promotion = BuildPromotion([product]);

        var result = _repository.Add(promotion);

        Assert.AreNotEqual(0, result.Id);
    }

    [TestMethod]
    public void GetById_ExistingPromotion_ReturnsPromotionWithProducts()
    {
        var product = SeedProduct("PROD001XX");
        var promotion = BuildPromotion([product]);
        _repository.Add(promotion);

        var result = _repository.GetById(promotion.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Products.Count);
    }

    [TestMethod]
    public void GetById_NonExistingPromotion_ReturnsNull()
    {
        var result = _repository.GetById(999);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetAll_WithPromotions_ReturnsAllPromotions()
    {
        var product = SeedProduct("PROD001XX");
        _repository.Add(BuildPromotion([product]));
        _repository.Add(BuildPromotion([product]));

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void Update_ExistingPromotion_UpdatesCorrectly()
    {
        var product = SeedProduct("PROD001XX");
        var promotion = BuildPromotion([product]);
        _repository.Add(promotion);
        promotion.DiscountPercentage = 50;

        var result = _repository.Update(promotion);

        Assert.AreEqual(50, result.DiscountPercentage);
    }

    [TestMethod]
    public void Delete_ExistingPromotion_RemovesPromotion()
    {
        var product = SeedProduct("PROD001XX");
        var promotion = BuildPromotion([product]);
        _repository.Add(promotion);

        _repository.Delete(promotion.Id);

        Assert.IsNull(_repository.GetById(promotion.Id));
    }

    [TestMethod]
    public void Exists_ExistingPromotion_ReturnsTrue()
    {
        var product = SeedProduct("PROD001XX");
        var promotion = BuildPromotion([product]);
        _repository.Add(promotion);

        Assert.IsTrue(_repository.Exists(promotion.Id));
    }

    [TestMethod]
    public void Exists_NonExistingPromotion_ReturnsFalse()
    {
        Assert.IsFalse(_repository.Exists(999));
    }

    [TestMethod]
    public void GetActive_WithinDateRange_ReturnsPromotion()
    {
        var product = SeedProduct("PROD001XX");
        _repository.Add(BuildPromotion([product],
            dateFrom: DateTime.Today.AddDays(-1),
            dateTo: DateTime.Today.AddDays(1)));

        var result = _repository.GetActive(DateTime.Today, null, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetActive_ExpiredPromotion_ReturnsEmpty()
    {
        var product = SeedProduct("PROD001XX");
        _repository.Add(BuildPromotion([product],
            dateFrom: DateTime.Today.AddDays(-10),
            dateTo: DateTime.Today.AddDays(-1)));

        var result = _repository.GetActive(DateTime.Today, null, null);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetActive_FilterByCommercialLine_ReturnsMatchingPromotion()
    {
        var product1 = SeedProduct("PROD001XX", CommercialLine.MinutasClasicas);
        var product2 = SeedProduct("PROD002XX", CommercialLine.ComboBurgers);
        _repository.Add(BuildPromotion([product1]));
        _repository.Add(BuildPromotion([product2]));

        var result = _repository.GetActive(DateTime.Today,
            CommercialLine.MinutasClasicas, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetActive_FilterByProductId_ReturnsMatchingPromotion()
    {
        var product1 = SeedProduct("PROD001XX");
        var product2 = SeedProduct("PROD002XX");
        _repository.Add(BuildPromotion([product1]));
        _repository.Add(BuildPromotion([product2]));

        var result = _repository.GetActive(DateTime.Today, null, product1.Id);

        Assert.AreEqual(1, result.Count());
        Assert.IsTrue(result.First().Products.Any(p => p.Id == product1.Id));
    }

    [TestMethod]
    public void GetActiveForProducts_ProductHasActivePromotion_ReturnsPromotion()
    {
        var product = SeedProduct("PROD001XX");
        _repository.Add(BuildPromotion([product]));

        var result = _repository.GetActiveForProducts(DateTime.Today, [product.Id]);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetActiveForProducts_ProductHasNoActivePromotion_ReturnsEmpty()
    {
        var product = SeedProduct("PROD001XX");

        var result = _repository.GetActiveForProducts(DateTime.Today, [product.Id]);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void AddProduct_ExistingPromotion_AddsProductToPromotion()
    {
        var product1 = SeedProduct("PROD001XX");
        var product2 = SeedProduct("PROD002XX");
        var promotion = BuildPromotion([product1]);
        _repository.Add(promotion);

        var result = _repository.AddProduct(promotion.Id, product2);

        Assert.AreEqual(2, result.Products.Count);
        Assert.IsTrue(result.Products.Any(p => p.Id == product2.Id));
    }

    [TestMethod]
    public void AddProduct_NonExistingPromotion_ThrowsKeyNotFoundException()
    {
        var product = SeedProduct("PROD001XX");

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _repository.AddProduct(999, product));
    }

    [TestMethod]
    public void RemoveProduct_ExistingPromotion_RemovesProductFromPromotion()
    {
        var product = SeedProduct("PROD001XX");
        var promotion = BuildPromotion([product]);
        _repository.Add(promotion);

        var result = _repository.RemoveProduct(promotion.Id, product);

        Assert.AreEqual(0, result.Products.Count);
    }

    [TestMethod]
    public void RemoveProduct_NonExistingPromotion_ThrowsKeyNotFoundException()
    {
        var product = SeedProduct("PROD001XX");

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _repository.RemoveProduct(999, product));
    }

    private Product SeedProduct(string code,
        CommercialLine commercialLine = CommercialLine.MinutasClasicas)
    {
        var product = new Product
        {
            Code = code,
            Name = "Producto de prueba",
            Description = "Descripcion del producto de prueba larga",
            CommercialLine = commercialLine,
            Category = Category.Parrilla,
            Photos = ["photo1.jpg"],
            Price = 100,
            IsActive = true
        };
        _context.Products.Add(product);
        _context.SaveChanges();
        return product;
    }

    private static Promotion BuildPromotion(List<Product> products,
        DateTime? dateFrom = null, DateTime? dateTo = null)
    {
        var from = dateFrom ?? DateTime.Today.AddDays(-1);
        return new Promotion
        {
            Name = "Promocion de prueba",
            DateFrom = from,
            DateTo = dateTo ?? from.AddDays(5),
            DiscountPercentage = 10,
            Products = products
        };
    }
}
