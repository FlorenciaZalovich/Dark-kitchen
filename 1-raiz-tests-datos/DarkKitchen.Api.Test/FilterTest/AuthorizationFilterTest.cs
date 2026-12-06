using System.Net;
using DarkKitchen.Api.Filters;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Moq;

namespace DarkKitchen.Api.Test.FilterTest;

[TestClass]
public class AuthorizationFilterTest
{
    private Mock<ITokenService> _tokenServiceMock = null!;
    private AuthorizationFilter _filter = null!;

    [TestInitialize]
    public void Setup()
    {
        _tokenServiceMock = new Mock<ITokenService>();
        _filter = new AuthorizationFilter("Client");
    }

    private AuthorizationFilterContext BuildContext(string? token = null)
    {
        var httpContext = new DefaultHttpContext();
        if(token != null)
        {
            httpContext.Request.Headers["Authorization"] = token;
        }

        var serviceProvider = new Mock<IServiceProvider>();
        serviceProvider
            .Setup(s => s.GetService(typeof(ITokenService)))
            .Returns(_tokenServiceMock.Object);
        httpContext.RequestServices = serviceProvider.Object;

        return new AuthorizationFilterContext(
            new ActionContext(httpContext, new RouteData(), new ActionDescriptor()),
            []);
    }

    [TestMethod]
    public void OnAuthorization_WithNoToken_Returns401()
    {
        var context = BuildContext();

        _filter.OnAuthorization(context);

        var result = context.Result as ObjectResult;
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, result?.StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WithValidTokenAndCorrectRole_SetsUserInContext()
    {
        var user = new User { Id = 1, Email = "juan@email.com", Role = UserRole.Client };
        _tokenServiceMock.Setup(s => s.IsTokenValid("valid-token", "Client")).Returns(true);
        _tokenServiceMock.Setup(s => s.GetUserByToken("valid-token")).Returns(user);

        var context = BuildContext("valid-token");

        _filter.OnAuthorization(context);

        Assert.IsNull(context.Result);
        Assert.AreEqual(user, context.HttpContext.Items["user"]);
    }

    [TestMethod]
    public void OnAuthorization_WithBearerTokenAndCorrectRole_SetsUserInContext()
    {
        var user = new User { Id = 1, Email = "juan@email.com", Role = UserRole.Client };
        _tokenServiceMock.Setup(s => s.IsTokenValid("valid-token", "Client")).Returns(true);
        _tokenServiceMock.Setup(s => s.GetUserByToken("valid-token")).Returns(user);

        var context = BuildContext("Bearer valid-token");

        _filter.OnAuthorization(context);

        Assert.IsNull(context.Result);
        Assert.AreEqual(user, context.HttpContext.Items["user"]);
    }

    [TestMethod]
    public void OnAuthorization_WithValidTokenAndWrongRole_Returns403()
    {
        _tokenServiceMock.Setup(s => s.IsTokenValid("valid-token", "Client")).Returns(false);

        var context = BuildContext("valid-token");

        _filter.OnAuthorization(context);

        var result = context.Result as ObjectResult;
        Assert.AreEqual((int)HttpStatusCode.Forbidden, result?.StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WithInvalidToken_Returns500()
    {
        _tokenServiceMock
            .Setup(s => s.IsTokenValid("invalid-token", "Client"))
            .Throws(new Exception("error"));

        var context = BuildContext("invalid-token");

        _filter.OnAuthorization(context);

        var result = context.Result as ObjectResult;
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, result?.StatusCode);
    }
}
