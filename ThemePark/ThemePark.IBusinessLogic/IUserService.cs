namespace ThemePark.IBusinessLogic;

public interface IUserService
{
    object Register(object request);
    object UpdateProfile(object request);
    object GetAllUsers();
}
