namespace ThemePark.Entities;

public class Session
{
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
}