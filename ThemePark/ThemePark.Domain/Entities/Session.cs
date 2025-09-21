namespace ThemePark.Entities;

public class Session
{
    public Guid UserId { get; set; }
    private string _token = string.Empty;
    public string Token
    {
        get => _token;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("El token no puede estar vacío o nulo");
            }

            _token = value;
        }
    }

    public DateTime ExpirationDate { get; set; }

    public DateTime CreatedAt { get; set; }
}