using ThemePark.Entities;

namespace ThemePark.IBusinessLogic;

public interface IUserService
{
    User Register(User user);
    object UpdateProfile(object request);
    object GetAllUsers();
    object GetUserById(object id);
}
