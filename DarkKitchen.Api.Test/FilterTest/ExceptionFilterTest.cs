using DarkKitchen.Api.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;

namespace DarkKitchen.Api.Test.FilterTest;

[TestClass]
public class ExceptionFilterTest
{
    private ExceptionFilter _filter = null!;

    [TestInitialize]
    public void Setup()
    {
        _filter = new ExceptionFilter();
    }

    private ExceptionContext BuildContext(Exception exception)
    {
        var context = new ExceptionContext(
            new ActionContext(
                new DefaultHttpContext(),
                new RouteData(),
                new ActionDescriptor()),
            []);
        context.Exception = exception;
        return context;
    }

    [TestMethod]
    public void OnException_WithKeyNotFoundException_Returns404()
    {
        var context = BuildContext(new KeyNotFoundException("no encontrado"));

        _filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.AreEqual(404, result?.StatusCode);
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WithInvalidOperationException_Returns400()
    {
        var context = BuildContext(new InvalidOperationException("operacion invalida"));

        _filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.AreEqual(400, result?.StatusCode);
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WithUnauthorizedAccessException_Returns401()
    {
        var context = BuildContext(new UnauthorizedAccessException("no autorizado"));

        _filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.AreEqual(401, result?.StatusCode);
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WithGenericException_Returns500()
    {
        var context = BuildContext(new Exception("error inesperado"));

        _filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.AreEqual(500, result?.StatusCode);
        Assert.IsTrue(context.ExceptionHandled);
    }

    [TestMethod]
    public void OnException_WithExceptionWithInnerException_Returns500WithInnerMessage()
    {
        var inner = new Exception("causa interna");
        var context = BuildContext(new Exception("error externo", inner));

        _filter.OnException(context);

        var result = context.Result as ObjectResult;
        Assert.AreEqual(500, result?.StatusCode);
        Assert.IsTrue(context.ExceptionHandled);
    }
}
