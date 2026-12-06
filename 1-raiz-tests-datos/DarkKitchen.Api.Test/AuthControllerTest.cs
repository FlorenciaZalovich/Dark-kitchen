using DarkKitchen.Api.Controllers;
using DarkKitchen.Api.Models.Auth;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace DarkKitchen.Api.Test;

[TestClass]
public class AuthControllerTest
{
    private Mock<IUserService> _userServiceMock = null!;
    private Mock<ITokenService> _tokenServiceMock = null!;
    private AuthController _controller = null!;

    private User GetValidUser() => new User
    {
        Id = 1,
        Name = "Juan",
        Surname = "Perez",
        Email = "juan@email.com",
        Role = UserRole.Client
    };

    [TestInitialize]
    public void Setup()
    {
        _userServiceMock = new Mock<IUserService>(MockBehavior.Strict);
        _tokenServiceMock = new Mock<ITokenService>(MockBehavior.Strict);
        _controller = new AuthController(_userServiceMock.Object, _tokenServiceMock.Object);
    }

    [TestMethod]
    public void Login_WithValidCredentials_ReturnsOkWithToken()
    {
        var user = GetValidUser();
        var dto = new LoginRequest { Email = "juan@email.com", Password = "Pass@1234567890" };
        _userServiceMock.Setup(s => s.Login(dto.Email, dto.Password)).Returns(user);
        _tokenServiceMock.Setup(s => s.GenerateToken(user)).Returns("fake-jwt-token");

        var result = _controller.Login(dto);

        var ok = result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreEqual(200, ok.StatusCode);
    }

    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void Login_WithInvalidCredentials_ThrowsUnauthorizedAccessException()
    {
        var dto = new LoginRequest { Email = "juan@email.com", Password = "wrongpassword" };
        _userServiceMock
            .Setup(s => s.Login(dto.Email, dto.Password))
            .Throws(new UnauthorizedAccessException("Credenciales inválidas"));

        _controller.Login(dto);
    }

    [TestMethod]
    [ExpectedException(typeof(KeyNotFoundException))]
    public void Login_WithNonExistingEmail_ThrowsKeyNotFoundException()
    {
        var dto = new LoginRequest { Email = "noexiste@email.com", Password = "Pass@1234567890" };
        _userServiceMock
            .Setup(s => s.Login(dto.Email, dto.Password))
            .Throws(new KeyNotFoundException("Usuario no encontrado"));

        _controller.Login(dto);
    }
}
