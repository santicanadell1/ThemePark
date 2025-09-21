using ThemePark.Models.Users;

namespace ThemePark.IBusinessLogic;

public interface IAuthService
{
    UserLoginResponse Login(UserLoginRequest request);
}
