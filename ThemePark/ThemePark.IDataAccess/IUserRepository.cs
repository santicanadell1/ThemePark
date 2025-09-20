using ThemePark.Entities;

namespace ThemePark.IDataAccess;

public interface IUserRepository
{
    User Add(User user);
}
