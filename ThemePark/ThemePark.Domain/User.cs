using ThemePark.Domain.Enums;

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

    private string _apellido = string.Empty;

    public string Apellido
    {
        get => _apellido;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Apellido cannot be null, empty or whitespace", nameof(Apellido));
            }

            _apellido = value;
        }
    }

    public string Contraseña { get; set; } = string.Empty;

    private DateTime _fechaNacimiento;

    public DateTime FechaNacimiento
    {
        get => _fechaNacimiento;
        set
        {
            if (value > DateTime.Now)
            {
                throw new ArgumentException("FechaNacimiento cannot be in the future", nameof(FechaNacimiento));
            }

            _fechaNacimiento = value;
        }
    }

    public NivelMembresia NivelMembresia { get; set; } = NivelMembresia.Estándar;

    public Rol Rol { get; set; } = Rol.Visitante;

    public DateTime FechaRegistro { get; set; }
}