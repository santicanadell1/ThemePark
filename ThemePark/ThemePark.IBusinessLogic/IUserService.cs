using ThemePark.Entities;

namespace ThemePark.IBusinessLogic;

public interface IUserService
{
    User Register(User user);
    User UpdateProfile(User user);
    object GetAllUsers();
    object GetUserById(object id);
}
