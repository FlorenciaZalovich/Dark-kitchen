using DarkKitchen.Api.Models.Auth;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IUserService userService, ITokenService tokenService) : ControllerBase
{
    private readonly IUserService _userService = userService;
    private readonly ITokenService _tokenService = tokenService;

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest model)
    {
        var user = _userService.Login(model.Email, model.Password);
        var token = _tokenService.GenerateToken(user);
        return Ok(LoginResponse.FromUser(user, token));
    }
}
