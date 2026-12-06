using DarkKitchen.Api.Filters;
using DarkKitchen.Api.Models.User;
using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterUserRequest model)
    {
        var created = _userService.Register(model.ToDomain());
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            UserResponse.FromDomain(created));
    }

    [HttpGet("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult GetById([FromRoute] int id)
    {
        var user = _userService.GetById(id);
        return Ok(UserResponse.FromDomain(user));
    }

    [HttpGet]
    [AuthorizationFilter("Admin")]
    public IActionResult GetByNameAndSurname(
        [FromQuery] string name = "",
        [FromQuery] string surname = "")
    {
        var users = _userService.GetByNameAndSurname(name, surname);
        return Ok(users.Select(UserResponse.FromDomain));
    }

    [HttpPut("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult Update([FromRoute] int id, [FromBody] RegisterUserRequest model)
    {
        var requestingUser = (User)HttpContext.Items["user"]!;
        var userToUpdate = model.ToDomain();
        userToUpdate.Id = id;
        var updated = _userService.Update(requestingUser.Id, userToUpdate);
        return Ok(UserResponse.FromDomain(updated));
    }

    [HttpDelete("{id}")]
    [AuthorizationFilter("Admin")]
    public IActionResult Delete([FromRoute] int id)
    {
        var requestingUser = (User)HttpContext.Items["user"]!;
        _userService.Delete(requestingUser.Id, id);
        return NoContent();
    }

    [HttpPost]
    [AuthorizationFilter("Admin")]
    public IActionResult Create([FromBody] CreateUserRequest model)
    {
        var created = _userService.Register(model.ToDomain());
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, UserResponse.FromDomain(created));
    }
}
