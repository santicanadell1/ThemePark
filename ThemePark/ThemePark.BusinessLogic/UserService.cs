using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;

    public User Register(User user)
    {
        return _userRepository.Add(user);
    }

    public object UpdateProfile(object request)
    {
        throw new NotImplementedException();
    }

    public object GetAllUsers()
    {
        throw new NotImplementedException();
    }

    public object GetUserById(object id)
    {
        throw new NotImplementedException();
    }
}
