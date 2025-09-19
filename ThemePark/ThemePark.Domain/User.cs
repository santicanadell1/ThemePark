namespace ThemePark.Domain;

public class User
{
    private string _nombre = string.Empty;

    public Guid Id { get; set; }

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Nombre cannot be null, empty or whitespace", nameof(Nombre));
            }

            _nombre = value;
        }
    }

    public string Email { get; set; } = string.Empty;
}