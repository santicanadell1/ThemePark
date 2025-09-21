namespace ThemePark.Models.Users;

public class UserLoginResponse
{
    public string Token { get; set; } = string.Empty;
    public UserWithAllResponse? User { get; set; }
}
