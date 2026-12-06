using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;
using Moq;

[TestClass]
public class ProductServiceTest
{
    private Mock<IProductRepository> _productRepositoryMock = null!;
    private ProductService _productService = null!;

    private static Product GetValidProduct() => new()
    {
        Code = "PROD1",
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
        _productRepositoryMock = new Mock<IProductRepository>(MockBehavior.Strict);
        var auditLogObserver = new AuditLogObserver(new Mock<IAuditLogService>().Object);
        _productService = new ProductService(_productRepositoryMock.Object, auditLogObserver);
    }

    [TestMethod]
    public void Create_WithValidProduct_ShouldReturnProduct()
    {
        var product = GetValidProduct();
        _productRepositoryMock.Setup(r => r.Add(product)).Returns(product);
        _productRepositoryMock.Setup(r => r.GetByCode(product.Code)).Returns((Product)null!);

        var result = _productService.Create(product, "admin@test.com");

        Assert.AreEqual(product, result);
    }

    [TestMethod]
    public void Create_WithExistingCode_ShouldThrowException()
    {
        var product = GetValidProduct();
        _productRepositoryMock.Setup(r => r.GetByCode("PROD1")).Returns(product);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _productService.Create(product, "admin@test.com"));
    }

    [TestMethod]
    public void Create_WithInactiveProduct_ShouldThrowException()
    {
        var product = GetValidProduct();
        product.IsActive = false;

        Assert.ThrowsException<InvalidOperationException>(() =>
            _productService.Create(product, "admin@test.com"));
    }

    [TestMethod]
    public void Update_WithValidProduct_ShouldReturnUpdatedProduct()
    {
        var product = GetValidProduct();
        product.Id = 1;
        _productRepositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _productRepositoryMock.Setup(r => r.Update(product)).Returns(product);

        var result = _productService.Update(1, product, "admin@test.com");

        Assert.AreEqual(product, result);
    }

    [TestMethod]
    public void Update_WithNonExistingProduct_ShouldThrowException()
    {
        var product = GetValidProduct();
        product.Id = 99;
        _productRepositoryMock.Setup(r => r.GetById(99)).Returns((Product)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _productService.Update(99, product, "admin@test.com"));
    }

    [TestMethod]
    public void GetAll_WithNoFilters_ShouldReturnAllProducts()
    {
        var products = new List<Product> { GetValidProduct() };
        _productRepositoryMock.Setup(r => r.GetAll(null, null, null)).Returns(products);

        var result = _productService.GetAll(null, null, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetAll_WithNameFilter_ShouldReturnFilteredProducts()
    {
        var products = new List<Product> { GetValidProduct() };
        _productRepositoryMock.Setup(r => r.GetAll("Hamburguesa clasica", null, null)).Returns(products);

        var result = _productService.GetAll("Hamburguesa clasica", null, null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetAll_WithNoResults_ShouldReturnEmptyList()
    {
        _productRepositoryMock.Setup(r => r.GetAll("NoExiste", null, null)).Returns([]);

        var result = _productService.GetAll("NoExiste", null, null);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void Delete_WithExistingProduct_ShouldDelete()
    {
        var product = GetValidProduct();
        product.Id = 1;
        _productRepositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _productRepositoryMock.Setup(r => r.Delete(1));

        _productService.Delete(1, "admin@test.com");

        _productRepositoryMock.Verify(r => r.Delete(1), Times.Once);
    }

    [TestMethod]
    public void Delete_WithNonExistingProduct_ShouldThrowException()
    {
        _productRepositoryMock.Setup(r => r.GetById(99)).Returns((Product)null!);

        Assert.ThrowsException<KeyNotFoundException>(() =>
            _productService.Delete(99, "admin@test.com"));
    }
}
