using DarkKitchen.Domain.Entities;
using DarkKitchen.IDataAccess;
using Microsoft.EntityFrameworkCore;

namespace DarkKitchen.DataAccess;

public class UserRepository(DarkKitchenContext context) : IUserRepository
{
    private readonly DarkKitchenContext _context = context;

    public User Add(User entity)
    {
        _context.Users.Add(entity);
        _context.SaveChanges();
        return entity;
    }

    public User? GetById(int id)
    => _context.Users.AsNoTracking().FirstOrDefault(u => u.Id == id);
    public IEnumerable<User> GetAll()
        => _context.Users.ToList();

    public User Update(User entity)
    {
        _context.Users.Update(entity);
        _context.SaveChanges();
        return entity;
    }

    public void Delete(int id)
    {
        var user = _context.Users.Find(id);
        if(user != null)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }
    }

    public bool Exists(int id)
        => _context.Users.Any(u => u.Id == id);

    public User? GetByEmail(string email)
    => _context.Users.AsNoTracking().FirstOrDefault(u => u.Email == email);

    public IEnumerable<User> GetByNameAndSurname(string? name, string? surname)
    {
        var query = _context.Users.AsQueryable();
        if(!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(u => u.Name.Contains(name));
        }

        if(!string.IsNullOrWhiteSpace(surname))
        {
            query = query.Where(u => u.Surname.Contains(surname));
        }

        return query.ToList();
    }
}
