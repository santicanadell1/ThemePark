using ThemePark.Entities;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ThemeParkDbContext _context;

    public UserRepository(ThemeParkDbContext context)
    {
        _context = context;
    }

    public User Add(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
        return user;
    }

    public bool ExistsByEmail(string email)
    {
        return _context.Users.Any(u => u.Email == email);
    }

    public List<User> GetAll()
    {
        return _context.Users.ToList();
    }

    public User? GetById(Guid id)
    {
        var user = _context.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            throw new ArgumentException($"Usuario con ID {id} no encontrado", nameof(id));
        }

        return user;
    }

    public User Update(User user)
    {
        var existingUser = GetById(user.Id);
        _context.Entry(existingUser).CurrentValues.SetValues(user);
        _context.SaveChanges();
        return user;
    }
}
