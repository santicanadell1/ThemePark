using ThemePark.Entities;

namespace ThemePark.IBusinessLogic;

public interface IAuthService
{
    Session Login(string email, string password);
    bool ValidateToken(string token);
}
