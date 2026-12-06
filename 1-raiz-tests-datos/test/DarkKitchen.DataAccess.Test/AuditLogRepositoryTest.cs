using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess.Test;

[TestClass]
public class AuditLogRepositoryTest
{
    private DarkKitchenContext _context = null!;
    private AuditLogRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DarkKitchenContext>()
            .UseSqlite($"DataSource={Guid.NewGuid()};Mode=Memory;Cache=Shared")
            .Options;

        _context = new DarkKitchenContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new AuditLogRepository(_context);
    }

    [TestMethod]
    public void Add_ValidAuditLog_ReturnsAuditLogWithId()
    {
        var auditLog = BuildAuditLog("Product", 1, "Product created");

        var result = _repository.Add(auditLog);

        Assert.AreNotEqual(0, result.Id);
    }

    [TestMethod]
    public void GetAll_FilterByEntityName_ReturnsMatchingLogs()
    {
        _repository.Add(BuildAuditLog("Product", 1, "Product created"));
        _repository.Add(BuildAuditLog("Promotion", 1, "Promotion created"));

        var result = _repository.GetAll(
            DateTime.Now.AddMinutes(-1),
            DateTime.Now.AddMinutes(1),
            "Product");

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual("Product", result.First().EntityName);
    }

    [TestMethod]
    public void GetAll_FilterByDateRange_ReturnsMatchingLogs()
    {
        _repository.Add(BuildAuditLog("Product", 1, "Product created",
            DateTime.Now.AddDays(-10)));
        _repository.Add(BuildAuditLog("Product", 2, "Product updated",
            DateTime.Now));

        var result = _repository.GetAll(
            DateTime.Now.AddMinutes(-1),
            DateTime.Now.AddMinutes(1),
            "Product");

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetAll_WithNoResults_ReturnsEmptyList()
    {
        var result = _repository.GetAll(
            DateTime.Now.AddMinutes(-1),
            DateTime.Now.AddMinutes(1),
            "Product");

        Assert.AreEqual(0, result.Count());
    }

    private static AuditLog BuildAuditLog(
        string entityName,
        int entityId,
        string description,
        DateTime? dateTime = null) => new()
        {
            EntityName = entityName,
            EntityId = entityId,
            Description = description,
            ResponsibleUser = "admin@test.com",
            DateTime = dateTime ?? DateTime.Now
        };
}
