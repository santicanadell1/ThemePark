using ThemePark.Entities;

namespace ThemePark.IDataAccess;

public interface IUserRepository
{
    User Add(User user);
    User Update(User user);
    User GetById(Guid id);
    bool ExistsByEmail(string email);
}
