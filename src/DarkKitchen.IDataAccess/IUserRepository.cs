using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IDataAccess;
public interface IUserRepository : IDataRepository<User>
{
    User? GetByEmail(string email);
    IEnumerable<User> GetByNameAndSurname(string? name, string? surname);
}
