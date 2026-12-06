using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.IBusinessLogic;
using Moq;

[TestClass]
public class AuditLogObserverTest
{
    private Mock<IAuditLogService> _auditLogServiceMock = null!;
    private AuditLogObserver _observer = null!;

    [TestInitialize]
    public void Setup()
    {
        _auditLogServiceMock = new Mock<IAuditLogService>(MockBehavior.Strict);
        _observer = new AuditLogObserver(_auditLogServiceMock.Object);
    }

    [TestMethod]
    public void OnProductCreated_LogsProductCreated()
    {
        _auditLogServiceMock.Setup(s => s.Log("Product", 1, "Product created", "admin@test.com"));

        _observer.OnProductCreated(1, "admin@test.com");

        _auditLogServiceMock.Verify(s => s.Log("Product", 1, "Product created", "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void OnProductUpdated_LogsProductUpdated()
    {
        _auditLogServiceMock.Setup(s => s.Log("Product", 1, "Product updated", "admin@test.com"));

        _observer.OnProductUpdated(1, "admin@test.com");

        _auditLogServiceMock.Verify(s => s.Log("Product", 1, "Product updated", "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void OnProductDeleted_LogsProductDeleted()
    {
        _auditLogServiceMock.Setup(s => s.Log("Product", 1, "Product deleted", "admin@test.com"));

        _observer.OnProductDeleted(1, "admin@test.com");

        _auditLogServiceMock.Verify(s => s.Log("Product", 1, "Product deleted", "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void OnPromotionCreated_LogsPromotionCreated()
    {
        _auditLogServiceMock.Setup(s => s.Log("Promotion", 1, "Promotion created", "admin@test.com"));

        _observer.OnPromotionCreated(1, "admin@test.com");

        _auditLogServiceMock.Verify(s => s.Log("Promotion", 1, "Promotion created", "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void OnPromotionUpdated_LogsPromotionUpdated()
    {
        _auditLogServiceMock.Setup(s => s.Log("Promotion", 1, "Promotion updated", "admin@test.com"));

        _observer.OnPromotionUpdated(1, "admin@test.com");

        _auditLogServiceMock.Verify(s => s.Log("Promotion", 1, "Promotion updated", "admin@test.com"), Times.Once);
    }

    [TestMethod]
    public void OnPromotionDeleted_LogsPromotionDeleted()
    {
        _auditLogServiceMock.Setup(s => s.Log("Promotion", 1, "Promotion deleted", "admin@test.com"));

        _observer.OnPromotionDeleted(1, "admin@test.com");

        _auditLogServiceMock.Verify(s => s.Log("Promotion", 1, "Promotion deleted", "admin@test.com"), Times.Once);
    }
}
