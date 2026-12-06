using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IBusinessLogic;

public interface ITokenService
{
    string GenerateToken(User user);
    bool IsTokenValid(string token, string role);
    User GetUserByToken(string token);
}
