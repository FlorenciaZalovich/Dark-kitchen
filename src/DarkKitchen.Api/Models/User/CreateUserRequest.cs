using DarkKitchen.Domain.Entities;

namespace DarkKitchen.Api.Models.User;

public class CreateUserRequest
{
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "UY";
    public UserRole Role { get; set; }

    public DarkKitchen.Domain.Entities.User ToDomain() => new DarkKitchen.Domain.Entities.User
    {
        Name = Name,
        Surname = Surname,
        Email = Email,
        Phone = Phone,
        Password = Password,
        CountryCode = CountryCode,
        Role = Role
    };
}
