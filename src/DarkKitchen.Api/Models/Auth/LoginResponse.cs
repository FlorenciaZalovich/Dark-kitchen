namespace DarkKitchen.Api.Models.Auth;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public static LoginResponse FromUser(DarkKitchen.Domain.Entities.User user, string token) => new LoginResponse
    {
        Token = token,
        Role = user.Role.ToString()
    };
}
