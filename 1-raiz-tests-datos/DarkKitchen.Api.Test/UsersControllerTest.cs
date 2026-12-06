using DarkKitchen.Api.Controllers;
using DarkKitchen.Api.Models.User;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class UsersControllerTest
{
    private Mock<IUserService> _userServiceMock = null!;
    private UsersController _controller = null!;

    private User GetValidUser() => new User
    {
        Id = 1,
        Name = "Juan",
        Surname = "Perez",
        Email = "juan@email.com",
        Phone = "+59894123456",
        Role = UserRole.Client
    };
    [TestInitialize]
    public void Setup()
    {
        _userServiceMock = new Mock<IUserService>(MockBehavior.Strict);
        _controller = new UsersController(_userServiceMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        _controller.HttpContext.Items["user"] = GetValidUser();
    }

    [TestMethod]
    public void Register_WithValidData_Returns201Created()
    {
        var user = GetValidUser();
        var model = new RegisterUserRequest
        {
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@email.com",
            Phone = "+59894123456",
            Password = "Pass@19283746A!",
            CountryCode = "UY"
        };
        _userServiceMock.Setup(s => s.Register(It.IsAny<User>())).Returns(user);

        var result = _controller.Register(model);

        var created = result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(201, created.StatusCode);
    }

    [TestMethod]
    public void RegisterUserModel_ToDomain_MapsAllProperties()
    {
        var model = new RegisterUserRequest
        {
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@email.com",
            Phone = "+59894123456",
            Password = "Pass@19283746A!",
            CountryCode = "UY"
        };

        var user = model.ToDomain();

        Assert.AreEqual(model.Name, user.Name);
        Assert.AreEqual(model.Surname, user.Surname);
        Assert.AreEqual(model.Email, user.Email);
        Assert.AreEqual(model.Phone, user.Phone);
        Assert.AreEqual(model.Password, user.Password);
        Assert.AreEqual(UserRole.Client, user.Role);
    }

    [TestMethod]
    public void UserResponseModel_FromDomain_MapsAllProperties()
    {
        var user = GetValidUser();

        var model = UserResponse.FromDomain(user);

        Assert.AreEqual(user.Id, model.Id);
        Assert.AreEqual(user.Name, model.Name);
        Assert.AreEqual(user.Surname, model.Surname);
        Assert.AreEqual(user.Email, model.Email);
        Assert.AreEqual("Client", model.Role);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Register_WithDuplicateEmail_ThrowsInvalidOperationException()
    {
        var model = new RegisterUserRequest
        {
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@email.com",
            Phone = "+59894123456",
            Password = "Pass@19283746A!",
            CountryCode = "UY"
        };
        _userServiceMock
            .Setup(s => s.Register(It.IsAny<User>()))
            .Throws(new InvalidOperationException("Email ya registrado"));

        _controller.Register(model);
    }

    [TestMethod]
    public void GetById_WithExistingId_ReturnsOk()
    {
        var user = GetValidUser();
        _userServiceMock.Setup(s => s.GetById(1)).Returns(user);

        var result = _controller.GetById(1);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void GetById_WithNonExistingId_ThrowsKeyNotFoundException()
    {
        _userServiceMock
            .Setup(s => s.GetById(999))
            .Throws(new KeyNotFoundException("Usuario no encontrado"));

        _controller.GetById(999);
    }

    [TestMethod]
    public void GetByNameAndSurname_WithValidFilters_ReturnsOk()
    {
        var users = new List<User> { GetValidUser() };
        _userServiceMock.Setup(s => s.GetByNameAndSurname("Juan", "Perez")).Returns(users);

        var result = _controller.GetByNameAndSurname("Juan", "Perez");

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Update_WithValidData_ReturnsOk()
    {
        var user = GetValidUser();
        var model = new RegisterUserRequest
        {
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@email.com",
            Phone = "+59894123456",
            Password = "Pass@19283746A!",
            CountryCode = "UY"
        };
        _userServiceMock.Setup(s => s.Update(1, It.IsAny<User>())).Returns(user);

        var result = _controller.Update(1, model);
        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    public void Delete_WithExistingId_ReturnsNoContent()
    {
        _userServiceMock.Setup(s => s.Delete(1, 1));

        var result = _controller.Delete(1);

        var noContent = result as NoContentResult;
        Assert.IsNotNull(noContent);
        Assert.AreEqual(204, noContent.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Delete_WithNonExistingId_ThrowsKeyNotFoundException()
    {
        _userServiceMock
            .Setup(s => s.Delete(1, 999))
            .Throws(new KeyNotFoundException("Usuario no encontrado"));

        _controller.Delete(999);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Delete_WithSameId_ThrowsInvalidOperationException()
    {
        _userServiceMock
            .Setup(s => s.Delete(1, 1))
            .Throws(new InvalidOperationException("Un usuario no puede eliminarse a sí mismo"));

        _controller.Delete(1);
    }

    [TestMethod]
    public void Create_WithValidData_Returns201Created()
    {
        var user = GetValidUser();
        var model = new CreateUserRequest
        {
            Name = "Juan",
            Surname = "Perez",
            Email = "juan2@email.com",
            Phone = "+59894123456",
            Password = "Pass@19283746A!",
            CountryCode = "UY",
            Role = UserRole.Dispatcher
        };
        _userServiceMock.Setup(s => s.Register(It.IsAny<User>())).Returns(user);

        var result = _controller.Create(model);

        var created = result as CreatedAtActionResult;
        Assert.IsNotNull(created);
        Assert.AreEqual(201, created.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Create_WithDuplicateEmail_ThrowsInvalidOperationException()
    {
        var model = new CreateUserRequest
        {
            Name = "Juan",
            Surname = "Perez",
            Email = "juan@email.com",
            Phone = "+59894123456",
            Password = "Pass@19283746A!",
            CountryCode = "UY",
            Role = UserRole.Dispatcher
        };
        _userServiceMock
            .Setup(s => s.Register(It.IsAny<User>()))
            .Throws(new InvalidOperationException("Email ya registrado"));

        _controller.Create(model);
    }
}
