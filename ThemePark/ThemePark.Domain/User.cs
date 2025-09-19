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

    private string _email = string.Empty;

    public string Email
    {
        get => _email;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                try
                {
                    var mailAddress = new System.Net.Mail.MailAddress(value);
                }
                catch (FormatException)
                {
                    throw new ArgumentException("Email format is invalid", nameof(Email));
                }
            }

            _email = value;
        }
    }

    public string Apellido { get; set; } = string.Empty;
}