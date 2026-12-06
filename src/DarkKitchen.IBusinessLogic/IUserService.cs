using DarkKitchen.Domain.Entities;

namespace DarkKitchen.IBusinessLogic;
public interface IUserService
{
    User Login(string email, string password);
    User Register(User user);
    User GetById(int id);
    IEnumerable<User> GetByNameAndSurname(string name, string surname);
    User Update(int requestingUserId, User user);
    void Delete(int requestingUserId, int userId);
    User? TryGetById(int id);
}
