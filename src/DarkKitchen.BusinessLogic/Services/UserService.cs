using DarkKitchen.Domain.Entities;
using DarkKitchen.IBusinessLogic;
using DarkKitchen.IDataAccess;
namespace DarkKitchen.BusinessLogic.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;

    public User Login(string email, string password)
    {
        var user = _userRepository.GetByEmail(email);
        ValidateCredentials(user, password);
        return user!;
    }

    private void ValidateCredentials(User? user, string password)
    {
        if(user == null || user.Password != password)
        {
            throw new InvalidOperationException("Invalid credentials.");
        }
    }

    public User Register(User user)
    {
        var existing = _userRepository.GetByEmail(user.Email);
        if(existing != null)
        {
            throw new InvalidOperationException("Email already registered.");
        }

        return _userRepository.Add(user);
    }

    public User GetById(int id)
    {
        var user = _userRepository.GetById(id);
        ValidateUserExists(user);
        return user!;
    }

    private void ValidateUserExists(User? user)
    {
        if(user == null)
        {
            throw new KeyNotFoundException("User not found.");
        }
    }

    public IEnumerable<User> GetByNameAndSurname(string name, string surname)
    {
        return _userRepository.GetByNameAndSurname(name, surname);
    }

    public User? TryGetById(int id)
    {
        return _userRepository.GetById(id);
    }

    public User Update(int requestingUserId, User user)
    {
        ValidateSelfAction(requestingUserId, user.Id);
        var existing = _userRepository.GetById(user.Id);
        ValidateUserExists(existing);
        var emailInUse = _userRepository.GetByEmail(user.Email);
        if(emailInUse != null && emailInUse.Id != user.Id)
        {
            throw new InvalidOperationException("Email already registered.");
        }

        return _userRepository.Update(user);
    }

    private void ValidateSelfAction(int requestingUserId, int targetUserId)
    {
        if(requestingUserId == targetUserId)
        {
            throw new InvalidOperationException("User cannot perform this action on itself.");
        }
    }

    public void Delete(int requestingUserId, int userId)
    {
        ValidateSelfAction(requestingUserId, userId);
        var existing = _userRepository.GetById(userId);
        ValidateUserExists(existing);
        _userRepository.Delete(userId);
    }
}
