using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;
using Moq;

[TestClass]
public class UserServiceTest
{
    private Mock<IUserRepository>? _userRepositoryMock;
    private UserService? _userService;

    [TestInitialize]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IUserRepository>(MockBehavior.Strict);
        _userService = new UserService(_userRepositoryMock.Object);
    }

    [TestMethod]
    public void Login_WithValidCredentials_ShouldReturnUser()
    {
        var user = new User
        {
            Email = "test@test.com",
            Password = "ValidPass1!ValidPass"
        };
        _userRepositoryMock.Setup(r => r.GetByEmail("test@test.com")).Returns(user);

        var result = _userService.Login("test@test.com", "ValidPass1!ValidPass");

        Assert.AreEqual(user, result);
    }

    [TestMethod]
    public void Login_WithInvalidEmail_ShouldThrowException()
    {
        _userRepositoryMock.Setup(r => r.GetByEmail("wrong@test.com")).Returns((User)null);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _userService.Login("wrong@test.com", "ValidPass1!ValidPass"));
    }

    [TestMethod]
    public void Login_WithInvalidPassword_ShouldThrowException()
    {
        var user = new User
        {
            Email = "test@test.com",
            Password = "ValidPass1!ValidPass"
        };
        _userRepositoryMock.Setup(r => r.GetByEmail("test@test.com")).Returns(user);

        Assert.ThrowsException<InvalidOperationException>(() =>
            _userService.Login("test@test.com", "WrongPass1!WrongPass"));
    }

    [TestMethod]
    public void Register_WithValidUser_ShouldReturnUser()
    {
        var user = new User
        {
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@test.com",
            Password = "ValidPass1!ValidPass",
            Phone = "+59894123456"
        };
        _userRepositoryMock.Setup(r => r.GetByEmail("juan@test.com")).Returns((User)null);
        _userRepositoryMock.Setup(r => r.Add(user)).Returns(user);

        var result = _userService.Register(user);

        Assert.AreEqual(user, result);
    }

    [TestMethod]
    public void Register_WithExistingEmail_ShouldThrowException()
    {
        var user = new User
        {
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@test.com",
            Password = "ValidPass1!ValidPass",
            Phone = "+59894123456"
        };
        _userRepositoryMock.Setup(r => r.GetByEmail("juan@test.com")).Returns(user);

        Assert.ThrowsException<InvalidOperationException>(() => _userService.Register(user));
    }

    [TestMethod]
    public void GetById_WithValidId_ShouldReturnUser()
    {
        var user = new User
        {
            Id = 1,
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@test.com",
            Password = "ValidPass1!ValidPass",
            Phone = "+59894123456"
        };
        _userRepositoryMock.Setup(r => r.GetById(1)).Returns(user);

        var result = _userService.GetById(1);

        Assert.AreEqual(user, result);
    }

    [TestMethod]
    public void GetById_WithInvalidId_ShouldThrowException()
    {
        _userRepositoryMock.Setup(r => r.GetById(99)).Returns((User)null);

        Assert.ThrowsException<KeyNotFoundException>(() => _userService.GetById(99));
    }

    [TestMethod]
    public void GetByNameAndSurname_WithValidData_ShouldReturnUsers()
    {
        var users = new List<User>
    {
        new User
        {
            Id = 1,
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@test.com",
            Password = "ValidPass1!ValidPass",
            Phone = "+59894123456"
        }
    };
        _userRepositoryMock.Setup(r => r.GetByNameAndSurname("Juan", "Perez")).Returns(users);

        var result = _userService.GetByNameAndSurname("Juan", "Perez");

        Assert.AreEqual(1, result.Count());
    }

    [TestMethod]
    public void GetByNameAndSurname_WithNoResults_ShouldReturnEmptyList()
    {
        _userRepositoryMock.Setup(r => r.GetByNameAndSurname("Nobody", "Unknown")).Returns([]);

        var result = _userService.GetByNameAndSurname("Nobody", "Unknown");

        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void Update_WithValidData_ShouldReturnUpdatedUser()
    {
        var user = new User
        {
            Id = 1,
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@test.com",
            Password = "ValidPass1!ValidPass",
            Phone = "+59894123456"
        };
        _userRepositoryMock.Setup(r => r.GetById(1)).Returns(user);
        _userRepositoryMock.Setup(r => r.GetByEmail("juan@test.com")).Returns((User)null!);
        _userRepositoryMock.Setup(r => r.Update(user)).Returns(user);

        var result = _userService.Update(2, user);

        Assert.AreEqual(user, result);
    }

    [TestMethod]
    public void Update_SelfUpdate_ShouldThrowException()
    {
        var user = new User
        {
            Id = 1,
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@test.com",
            Password = "ValidPass1!ValidPass",
            Phone = "+59894123456"
        };

        Assert.ThrowsException<InvalidOperationException>(() => _userService.Update(1, user));
    }

    [TestMethod]
    public void Update_WithNonExistingUser_ShouldThrowException()
    {
        var user = new User
        {
            Id = 99,
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@test.com",
            Password = "ValidPass1!ValidPass",
            Phone = "+59894123456"
        };
        _userRepositoryMock.Setup(r => r.GetById(99)).Returns((User)null);

        Assert.ThrowsException<KeyNotFoundException>(() => _userService.Update(2, user));
    }

    [TestMethod]
    public void Delete_WithValidData_ShouldDeleteUser()
    {
        var user = new User
        {
            Id = 1,
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@test.com",
            Password = "ValidPass1!ValidPass",
            Phone = "+59894123456"
        };
        _userRepositoryMock.Setup(r => r.GetById(1)).Returns(user);
        _userRepositoryMock.Setup(r => r.Delete(1));

        _userService.Delete(2, 1);

        _userRepositoryMock.Verify(r => r.Delete(1), Times.Once);
    }

    [TestMethod]
    public void Delete_SelfDelete_ShouldThrowException()
    {
        Assert.ThrowsException<InvalidOperationException>(() => _userService.Delete(1, 1));
    }

    [TestMethod]
    public void Delete_WithNonExistingUser_ShouldThrowException()
    {
        _userRepositoryMock.Setup(r => r.GetById(99)).Returns((User)null);

        Assert.ThrowsException<KeyNotFoundException>(() => _userService.Delete(2, 99));
    }

    [TestMethod]
    public void TryGetById_WithValidId_ReturnsUser()
    {
        var user = new User { Id = 1, Email = "juan@test.com" };
        _userRepositoryMock.Setup(r => r.GetById(1)).Returns(user);

        var result = _userService.TryGetById(1);

        Assert.AreEqual(user, result);
    }

    [TestMethod]
    public void TryGetById_WithNonExistingId_ReturnsNull()
    {
        _userRepositoryMock.Setup(r => r.GetById(99)).Returns((User)null);

        var result = _userService.TryGetById(99);

        Assert.IsNull(result);
    }

    [TestMethod]
    public void Update_WithEmailInUseByOtherUser_ThrowsException()
    {
        var user = new User { Id = 1, Email = "juan@test.com" };
        var otherUser = new User { Id = 2, Email = "juan@test.com" };
        _userRepositoryMock.Setup(r => r.GetById(1)).Returns(user);
        _userRepositoryMock.Setup(r => r.GetByEmail("juan@test.com")).Returns(otherUser);

        Assert.ThrowsException<InvalidOperationException>(() => _userService.Update(2, user));
    }
}
