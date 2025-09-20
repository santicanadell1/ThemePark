using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;

    public User Register(User user)
    {
        if (_userRepository.ExistsByEmail(user.Email))
        {
            throw new ArgumentException($"Ya existe un usuario registrado con el email: {user.Email}", nameof(user.Email));
        }

        return _userRepository.Add(user);
    }

    public User UpdateProfile(User user)
    {
        var existingUser = _userRepository.GetById(user.Id);
        if (existingUser == null)
        {
            throw new ArgumentException($"No existe un usuario con el ID: {user.Id}", nameof(user.Id));
        }

        return _userRepository.Update(user);
    }

    public List<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }

    public User GetUserById(Guid id)
    {
        var user = _userRepository.GetById(id);
        if (user == null)
        {
            throw new ArgumentException($"No existe un usuario con el ID: {id}", nameof(id));
        }

        return user;
    }
}
