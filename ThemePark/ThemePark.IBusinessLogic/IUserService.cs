using ThemePark.Entities;

namespace ThemePark.IBusinessLogic;

public interface IUserService
{
    User Register(User user);
    User UpdateProfile(User user);
    User UpdateUserPrivileges(User user);
    List<User> GetAllUsers();
    User GetUserById(Guid id);
    void Delete(Guid id);
}
