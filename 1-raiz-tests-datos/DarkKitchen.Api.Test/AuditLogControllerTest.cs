using DarkKitchen.Api.Controllers;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class AuditLogControllerTest
{
    private Mock<IAuditLogService> _auditLogServiceMock = null!;
    private AuditLogController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _auditLogServiceMock = new Mock<IAuditLogService>(MockBehavior.Strict);
        _controller = new AuditLogController(_auditLogServiceMock.Object);
    }

    [TestMethod]
    public void GetAll_WithValidFilters_ReturnsOk()
    {
        var dateFrom = DateTime.Now.AddHours(-1);
        var dateTo = DateTime.Now.AddHours(1);
        var logs = new List<AuditLog>
        {
            new() { EntityName = "Product", EntityId = 1, Description = "Product created", ResponsibleUser = "admin@test.com" }
        };
        _auditLogServiceMock.Setup(s => s.GetAll(dateFrom, dateTo, "Product", null)).Returns(logs);

        var result = _controller.GetAll(dateFrom, dateTo, "Product", null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetAll_WithNoResults_ReturnsEmptyList()
    {
        var dateFrom = DateTime.Now.AddHours(-1);
        var dateTo = DateTime.Now.AddHours(1);
        _auditLogServiceMock.Setup(s => s.GetAll(dateFrom, dateTo, "Product", null)).Returns([]);

        var result = _controller.GetAll(dateFrom, dateTo, "Product", null);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void GetAll_WithDateFromGreaterThanDateTo_ThrowsException()
    {
        var dateFrom = DateTime.Now.AddHours(1);
        var dateTo = DateTime.Now.AddHours(-1);
        _auditLogServiceMock
            .Setup(s => s.GetAll(dateFrom, dateTo, "Product", null))
            .Throws(new ArgumentException("DateFrom must be less than DateTo."));

        Assert.ThrowsException<ArgumentException>(() =>
            _controller.GetAll(dateFrom, dateTo, "Product", null));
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
        _auditLogServiceMock.Setup(s => s.GetAll(dateFrom, dateTo, "Product", 5)).Returns(logs);

        var result = _controller.GetAll(dateFrom, dateTo, "Product", 5);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }
}
