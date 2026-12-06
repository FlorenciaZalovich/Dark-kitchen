using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Events;
using DarkKitchen.IDataAccess;
using Moq;

[TestClass]
public class ProductServiceObserverTest
{
    private Mock<IProductRepository> _repositoryMock = null!;
    private Mock<IProductObserver> _observerMock = null!;
    private ProductService _service = null!;

    private static Product GetValidProduct() => new()
    {
        Code = "PROD00001",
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
        _repositoryMock = new Mock<IProductRepository>(MockBehavior.Strict);
        _observerMock = new Mock<IProductObserver>(MockBehavior.Strict);
        var auditLogObserver = new AuditLogObserver(new Mock<DarkKitchen.IBusinessLogic.IAuditLogService>().Object);
        _service = new ProductService(_repositoryMock.Object, auditLogObserver);
        _service.Subscribe(_observerMock.Object);
    }

    [TestMethod]
    public void Create_NotifiesObserver()
    {
        var product = GetValidProduct();
        _repositoryMock.Setup(r => r.GetByCode(product.Code)).Returns((Product)null!);
        _repositoryMock.Setup(r => r.Add(product)).Returns(product);
        _observerMock.Setup(o => o.OnProductCreated(It.IsAny<int>(), "admin@test.com"));

        _service.Create(product, "admin@test.com");

        _observerMock.Verify(o => o.OnProductCreated(product.Id, "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void Update_NotifiesObserver()
    {
        var product = GetValidProduct();
        product.Id = 1;
        _repositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _repositoryMock.Setup(r => r.Update(product)).Returns(product);
        _observerMock.Setup(o => o.OnProductUpdated(1, "admin@test.com"));

        _service.Update(1, product, "admin@test.com");

        _observerMock.Verify(o => o.OnProductUpdated(1, "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void Delete_NotifiesObserver()
    {
        var product = GetValidProduct();
        product.Id = 1;
        _repositoryMock.Setup(r => r.GetById(1)).Returns(product);
        _repositoryMock.Setup(r => r.Delete(1));
        _observerMock.Setup(o => o.OnProductDeleted(1, "admin@test.com"));

        _service.Delete(1, "admin@test.com");

        _observerMock.Verify(o => o.OnProductDeleted(1, "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void Unsubscribe_DoesNotNotifyObserver()
    {
        var product = GetValidProduct();
        _repositoryMock.Setup(r => r.GetByCode(product.Code)).Returns((Product)null!);
        _repositoryMock.Setup(r => r.Add(product)).Returns(product);
        _service.Unsubscribe(_observerMock.Object);

        _service.Create(product, "admin@test.com");

        _observerMock.Verify(o => o.OnProductCreated(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
    }
}
