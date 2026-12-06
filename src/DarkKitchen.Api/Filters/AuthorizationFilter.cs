using System.Net;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DarkKitchen.Api.Filters;

public class AuthorizationFilter(params string[] roles) : Attribute, IAuthorizationFilter
{
    private const string AuthorizationHeader = "Authorization";
    private const string BearerPrefix = "Bearer ";
    private readonly string[] _roles = roles;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var token = ExtractToken(context.HttpContext.Request.Headers[AuthorizationHeader].ToString());
        if(string.IsNullOrWhiteSpace(token))
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "Unauthenticated",
                Message = "You are not authenticated"
            })
            { StatusCode = (int)HttpStatusCode.Unauthorized };
            return;
        }

        try
        {
            var tokenService = GetTokenService(context);
            var isValid = _roles.Any(role => tokenService.IsTokenValid(token, role));
            if(!isValid)
            {
                context.Result = new ObjectResult(new
                {
                    InnerCode = "Unauthorized",
                    Message = "You are not authorized to access this resource"
                })
                { StatusCode = (int)HttpStatusCode.Forbidden };
            }
            else
            {
                var user = tokenService.GetUserByToken(token);
                context.HttpContext.Items.Add("user", user);
            }
        }
        catch(Exception)
        {
            context.Result = new ObjectResult(new
            {
                InnerCode = "InternalError",
                Message = "An error occurred while processing the request"
            })
            { StatusCode = (int)HttpStatusCode.InternalServerError };
        }
    }

    private ITokenService GetTokenService(AuthorizationFilterContext context)
    {
        return context.HttpContext.RequestServices.GetService(typeof(ITokenService)) as ITokenService;
    }

    private static string ExtractToken(string authorizationHeaderValue)
    {
        if(string.IsNullOrWhiteSpace(authorizationHeaderValue))
        {
            return string.Empty;
        }

        var headerValue = authorizationHeaderValue.Trim();
        if(headerValue.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return headerValue[BearerPrefix.Length..].Trim();
        }

        return headerValue;
    }
}
