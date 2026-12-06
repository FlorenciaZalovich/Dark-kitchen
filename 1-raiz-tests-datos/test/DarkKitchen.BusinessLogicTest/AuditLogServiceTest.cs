using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;
using Moq;

[TestClass]
public class AuditLogServiceTest
{
    private Mock<IAuditLogRepository> _repositoryMock = null!;
    private AuditLogService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _repositoryMock = new Mock<IAuditLogRepository>(MockBehavior.Strict);
        _service = new AuditLogService(_repositoryMock.Object);
    }

    [TestMethod]
    public void Log_WithValidData_SavesAuditLog()
    {
        var auditLog = new AuditLog
        {
            EntityName = "Product",
            EntityId = 1,
            Description = "Product created",
            ResponsibleUser = "admin@test.com"
        };
        _repositoryMock.Setup(r => r.Add(It.IsAny<AuditLog>())).Returns(auditLog);

        _service.Log("Product", 1, "Product created", "admin@test.com");

        _repositoryMock.Verify(r => r.Add(It.IsAny<AuditLog>()), Times.Once);
    }

    [TestMethod]
    public void GetAll_WithValidFilters_ReturnsLogs()
    {
        var dateFrom = DateTime.Now.AddHours(-1);
        var dateTo = DateTime.Now.AddHours(1);
        var logs = new List<AuditLog>
        {
            new() { EntityName = "Product", EntityId = 1, Description = "Product created", ResponsibleUser = "admin@test.com" }
        };
        _repositoryMock.Setup(r => r.GetAll(dateFrom, dateTo, "Product", null)).Returns(logs);

        var result = _service.GetAll(dateFrom, dateTo, "Product", null);

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetAll_WithDateFromGreaterThanDateTo_ThrowsException()
    {
        var dateFrom = DateTime.Now.AddHours(1);
        var dateTo = DateTime.Now.AddHours(-1);

        Assert.ThrowsException<ArgumentException>(() =>
            _service.GetAll(dateFrom, dateTo, "Product", null));
    }

    [TestMethod]
    public void GetAll_WithNoResults_ReturnsEmptyList()
    {
        var dateFrom = DateTime.Now.AddHours(-1);
        var dateTo = DateTime.Now.AddHours(1);
        _repositoryMock.Setup(r => r.GetAll(dateFrom, dateTo, "Product", null)).Returns([]);

        var result = _service.GetAll(dateFrom, dateTo, "Product", null);

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetAll_WithEntityId_ReturnsFilteredLogs()
    {
        var dateFrom = DateTime.Now.AddHours(-1);
        var dateTo = DateTime.Now.AddHours(1);
        var logs = new List<AuditLog>
        {
            new() { EntityName = "Product", EntityId = 5, Description = "Product updated", ResponsibleUser = "admin@test.com" }
        };
        _repositoryMock.Setup(r => r.GetAll(dateFrom, dateTo, "Product", 5)).Returns(logs);

        var result = _service.GetAll(dateFrom, dateTo, "Product", 5);

        Assert.AreEqual(1, result.Count());
    }
}
