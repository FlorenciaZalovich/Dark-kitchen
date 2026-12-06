namespace DarkKitchen.Api.Models.User;

public class UserResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public static UserResponse FromDomain(Domain.Entities.User user) => new UserResponse
    {
        Id = user.Id,
        Name = user.Name,
        Surname = user.Surname,
        Email = user.Email,
        Phone = user.Phone,
        Role = user.Role.ToString()
    };
}
