using System.Net;
using DarkKitchen.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DarkKitchen.Api.Filters;

public class ExceptionFilter : IExceptionFilter
{
    private readonly Dictionary<Type, HttpStatusCode> _statusCodes = new()
    {
        { typeof(ArgumentException), HttpStatusCode.BadRequest },
        { typeof(InvalidOperationException), HttpStatusCode.BadRequest },
        { typeof(KeyNotFoundException), HttpStatusCode.NotFound },
        { typeof(UnauthorizedAccessException), HttpStatusCode.Unauthorized },
        { typeof(NullReferenceException), HttpStatusCode.InternalServerError },
        { typeof(InvalidCastException), HttpStatusCode.BadRequest },
        { typeof(FormatException), HttpStatusCode.BadRequest },
        { typeof(ForbiddenException), HttpStatusCode.Forbidden },
    };

    public void OnException(ExceptionContext context)
    {
        if(_statusCodes.TryGetValue(context.Exception.GetType(), out var statusCode))
        {
            context.Result = new ObjectResult(new
            {
                Message = context.Exception.Message,
                StatusCode = (int)statusCode
            })
            { StatusCode = (int)statusCode };
        }
        else
        {
            context.Result = new ObjectResult(new
            {
                Message = context.Exception.Message,
                InnerMessage = context.Exception.InnerException?.Message,
                StatusCode = 500
            })
            { StatusCode = (int)HttpStatusCode.InternalServerError };
        }

        context.ExceptionHandled = true;
    }
}
