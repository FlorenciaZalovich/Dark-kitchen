using DarkKitchen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess.Test;

[TestClass]
public class UserRepositoryTest
{
    private DarkKitchenContext _context = null!;
    private UserRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<DarkKitchenContext>()
            .UseSqlite("DataSource=:memory:")
            .Options;

        _context = new DarkKitchenContext(options);
        _context.Database.OpenConnection();
        _context.Database.EnsureCreated();
        _repository = new UserRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.CloseConnection();
        _context.Dispose();
    }

    [TestMethod]
    public void Add_ValidUser_ReturnsUserWithId()
    {
        var user = BuildUser("ana@example.com");

        var result = _repository.Add(user);

        Assert.AreNotEqual(0, result.Id);
    }

    [TestMethod]
    public void GetById_ExistingUser_ReturnsUser()
    {
        var user = BuildUser("ana@example.com");
        _repository.Add(user);

        var result = _repository.GetById(user.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Email, result.Email);
    }

    [TestMethod]
    public void GetById_NonExistingUser_ReturnsNull()
    {
        var result = _repository.GetById(999);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetByEmail_ExistingEmail_ReturnsUser()
    {
        var user = BuildUser("ana@example.com");
        _repository.Add(user);

        var result = _repository.GetByEmail("ana@example.com");

        Assert.IsNotNull(result);
        Assert.AreEqual("ana@example.com", result.Email);
    }

    [TestMethod]
    public void GetByEmail_NonExistingEmail_ReturnsNull()
    {
        var result = _repository.GetByEmail("notfound@example.com");

        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetByNameAndSurname_FilterByName_ReturnsMatchingUsers()
    {
        _repository.Add(BuildUser("ana@example.com", name: "Ana"));
        _repository.Add(BuildUser("bob@example.com", name: "Bob"));

        var result = _repository.GetByNameAndSurname("Ana", null);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual("Ana", result.First().Name);
    }

    [TestMethod]
    public void GetByNameAndSurname_FilterBySurname_ReturnsMatchingUsers()
    {
        _repository.Add(BuildUser("ana@example.com", surname: "Garcia"));
        _repository.Add(BuildUser("bob@example.com", surname: "Lopez"));

        var result = _repository.GetByNameAndSurname(null, "Garcia");

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual("Garcia", result.First().Surname);
    }

    [TestMethod]
    public void GetByNameAndSurname_NoFilters_ReturnsAllUsers()
    {
        _repository.Add(BuildUser("ana@example.com"));
        _repository.Add(BuildUser("bob@example.com"));

        var result = _repository.GetByNameAndSurname(null, null);

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void GetAll_WithUsers_ReturnsAllUsers()
    {
        _repository.Add(BuildUser("ana@example.com"));
        _repository.Add(BuildUser("bob@example.com"));

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void Update_ExistingUser_UpdatesCorrectly()
    {
        var user = BuildUser("ana@example.com");
        _repository.Add(user);
        user.Name = "Updated";

        var result = _repository.Update(user);

        Assert.AreEqual("Updated", result.Name);
    }

    [TestMethod]
    public void Delete_ExistingUser_RemovesUser()
    {
        var user = BuildUser("ana@example.com");
        _repository.Add(user);

        _repository.Delete(user.Id);

        Assert.IsNull(_repository.GetById(user.Id));
    }

    [TestMethod]
    public void Exists_ExistingUser_ReturnsTrue()
    {
        var user = BuildUser("ana@example.com");
        _repository.Add(user);

        Assert.IsTrue(_repository.Exists(user.Id));
    }

    [TestMethod]
    public void Exists_NonExistingUser_ReturnsFalse()
    {
        Assert.IsFalse(_repository.Exists(999));
    }

    private static User BuildUser(string email, string name = "Ana",
        string surname = "Garcia")
    {
        return new User
        {
            Name = name,
            Surname = surname,
            Email = email,
            Password = "Segura@Pass1xyz!",
            Phone = "+59891234567",
            Role = UserRole.Client
        };
    }
}
