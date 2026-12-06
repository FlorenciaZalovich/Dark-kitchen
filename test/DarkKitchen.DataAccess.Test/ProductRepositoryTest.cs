using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess.Test;

[TestClass]
public class ProductRepositoryTest
{
    private DarkKitchenContext _context = null!;
    private ProductRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DarkKitchenContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new DarkKitchenContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new ProductRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    [TestMethod]
    public void Add_ValidProduct_ReturnsProductWithId()
    {
        var product = BuildProduct("PROD001XX", "Milanesa napolitana");

        var result = _repository.Add(product);

        Assert.AreNotEqual(0, result.Id);
    }

    [TestMethod]
    public void GetById_ExistingProduct_ReturnsProduct()
    {
        var product = BuildProduct("PROD001XX", "Milanesa napolitana");
        _repository.Add(product);

        var result = _repository.GetById(product.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(product.Code, result.Code);
    }

    [TestMethod]
    public void GetById_NonExistingProduct_ReturnsNull()
    {
        var result = _repository.GetById(999);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetByCode_ExistingCode_ReturnsProduct()
    {
        var product = BuildProduct("PROD001XX", "Milanesa napolitana");
        _repository.Add(product);

        var result = _repository.GetByCode("PROD001XX");

        Assert.IsNotNull(result);
        Assert.AreEqual("PROD001XX", result.Code);
    }

    [TestMethod]
    public void GetByCode_NonExistingCode_ReturnsNull()
    {
        var result = _repository.GetByCode("NOTEXIST1");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetAll_FilterByCommercialLine_ReturnsMatchingProducts()
    {
        _repository.Add(BuildProduct("PROD001XX", "Milanesa napolitana",
            commercialLine: CommercialLine.MinutasClasicas));
        _repository.Add(BuildProduct("PROD002XX", "Hamburguesa doble",
            commercialLine: CommercialLine.ComboBurgers));

        var result = _repository.GetAll(null, CommercialLine.MinutasClasicas, null);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual(CommercialLine.MinutasClasicas, result.First().CommercialLine);
    }

    [TestMethod]
    public void GetAll_FilterByCategory_ReturnsMatchingProducts()
    {
        _repository.Add(BuildProduct("PROD001XX", "Milanesa napolitana",
            category: Category.Parrilla));
        _repository.Add(BuildProduct("PROD002XX", "Fideos con tuco",
            category: Category.Pastas));

        var result = _repository.GetAll(null, null, [Category.Parrilla]);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual(Category.Parrilla, result.First().Category);
    }

    [TestMethod]
    public void GetAll_FilterByName_ReturnsMatchingProducts()
    {
        _repository.Add(BuildProduct("PROD001XX", "Milanesa napolitana"));
        _repository.Add(BuildProduct("PROD002XX", "Hamburguesa doble"));

        var result = _repository.GetAll("Milanesa", null, null);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual("Milanesa napolitana", result.First().Name);
    }

    [TestMethod]
    public void GetAll_NoFilters_ReturnsAllProducts()
    {
        _repository.Add(BuildProduct("PROD001XX", "Milanesa napolitana"));
        _repository.Add(BuildProduct("PROD002XX", "Hamburguesa doble"));

        var result = _repository.GetAll(null, null, null);

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void GetAll_WithProducts_ReturnsAllProducts()
    {
        _repository.Add(BuildProduct("PROD001XX", "Milanesa napolitana"));
        _repository.Add(BuildProduct("PROD002XX", "Hamburguesa doble"));

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void Update_ExistingProduct_UpdatesCorrectly()
    {
        var product = BuildProduct("PROD001XX", "Milanesa napolitana");
        _repository.Add(product);
        product.Name = "Milanesa con papas";

        var result = _repository.Update(product);

        Assert.AreEqual("Milanesa con papas", result.Name);
    }

    [TestMethod]
    public void Delete_ExistingProduct_RemovesProduct()
    {
        var product = BuildProduct("PROD001XX", "Milanesa napolitana");
        _repository.Add(product);

        _repository.Delete(product.Id);

        Assert.IsNull(_repository.GetById(product.Id));
    }

    [TestMethod]
    public void Exists_ExistingProduct_ReturnsTrue()
    {
        var product = BuildProduct("PROD001XX", "Milanesa napolitana");
        _repository.Add(product);

        Assert.IsTrue(_repository.Exists(product.Id));
    }

    [TestMethod]
    public void Exists_NonExistingProduct_ReturnsFalse()
    {
        Assert.IsFalse(_repository.Exists(999));
    }

    private static Product BuildProduct(
        string code,
        string name,
        CommercialLine commercialLine = CommercialLine.MinutasClasicas,
        Category category = Category.Parrilla)
    {
        return new Product
        {
            Code = code,
            Name = name,
            Description = "Descripcion del producto de prueba larga",
            CommercialLine = commercialLine,
            Category = category,
            Photos = ["photo1.jpg"],
            Price = 100,
            IsActive = true
        };
    }
}
