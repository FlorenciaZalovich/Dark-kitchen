using DarkKitchen.BusinessLogic.Services;
using DarkKitchen.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Moq;

namespace DarkKitchen.BusinessLogicTest;

[TestClass]
public class TokenServiceTest
{
    private TokenService _tokenService = null!;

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
        var configMock = new Mock<IConfiguration>();
        configMock.Setup(c => c["Jwt:Key"]).Returns("clave-super-secreta-de-al-menos-32-chars!!");
        configMock.Setup(c => c["Jwt:Issuer"]).Returns("DarkKitchen");
        configMock.Setup(c => c["Jwt:Audience"]).Returns("DarkKitchenClient");

        _tokenService = new TokenService(configMock.Object);
    }

    [TestMethod]
    public void GenerateToken_WithValidUser_ReturnsNonEmptyToken()
    {
        var user = GetValidUser();

        var token = _tokenService.GenerateToken(user);

        Assert.IsNotNull(token);
        Assert.IsFalse(string.IsNullOrEmpty(token));
    }

    [TestMethod]
    public void GenerateToken_WithValidUser_TokenHasThreeParts()
    {
        var user = GetValidUser();

        var token = _tokenService.GenerateToken(user);

        Assert.AreEqual(3, token.Split('.').Length);
    }

    [TestMethod]
    public void GenerateToken_ForDifferentRoles_ReturnsDifferentTokens()
    {
        var client = GetValidUser();
        var admin = GetValidUser();
        admin.Role = UserRole.Admin;

        var clientToken = _tokenService.GenerateToken(client);
        var adminToken = _tokenService.GenerateToken(admin);

        Assert.AreNotEqual(clientToken, adminToken);
    }

    [TestMethod]
    public void IsTokenValid_WithValidTokenAndCorrectRole_ReturnsTrue()
    {
        var user = GetValidUser();
        var token = _tokenService.GenerateToken(user);

        var result = _tokenService.IsTokenValid(token, "Client");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void IsTokenValid_WithValidTokenAndWrongRole_ReturnsFalse()
    {
        var user = GetValidUser();
        var token = _tokenService.GenerateToken(user);

        var result = _tokenService.IsTokenValid(token, "Admin");

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void IsTokenValid_WithInvalidToken_ReturnsFalse()
    {
        var result = _tokenService.IsTokenValid("token-invalido", "Client");

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void GetUserByToken_WithValidToken_ReturnsUserWithCorrectId()
    {
        var user = GetValidUser();
        var token = _tokenService.GenerateToken(user);

        var result = _tokenService.GetUserByToken(token);

        Assert.AreEqual(user.Id, result.Id);
    }

    [TestMethod]
    public void GetUserByToken_WithValidToken_ReturnsUserWithCorrectEmail()
    {
        var user = GetValidUser();
        var token = _tokenService.GenerateToken(user);

        var result = _tokenService.GetUserByToken(token);

        Assert.AreEqual(user.Email, result.Email);
    }

    [TestMethod]
    public void GetUserByToken_WithValidToken_ReturnsUserWithCorrectRole()
    {
        var user = GetValidUser();
        var token = _tokenService.GenerateToken(user);

        var result = _tokenService.GetUserByToken(token);

        Assert.AreEqual(user.Role, result.Role);
    }
}
