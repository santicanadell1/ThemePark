using ThemePark.Entities.Roles;
using ThemePark.Enums;
namespace ThemePark.Entities;

public class User
{
    private string _nombre = string.Empty;

    private Guid _id;

    public Guid Id
    {
        get => _id;
        set
        {
            if(value == Guid.Empty)
            {
                throw new ArgumentException("El Id no puede ser un Guid vacío", nameof(Id));
            }

            _id = value;
        }
    }

    public string Nombre
    {
        get => _nombre;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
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
            if(!string.IsNullOrEmpty(value))
            {
                try
                {
                    var mailAddress = new System.Net.Mail.MailAddress(value);
                }
                catch(FormatException)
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
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Apellido cannot be null, empty or whitespace", nameof(Apellido));
            }

            _apellido = value;
        }
    }

    private string _contraseña = string.Empty;
    public string Contraseña
    {
        get => _contraseña;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("La contraseña no puede ser nula, vacía o contener solo espacios en blanco", nameof(Contraseña));
            }

            _contraseña = value;
        }
    }

    private DateTime _fechaNacimiento;
    public DateTime FechaNacimiento
    {
        get => _fechaNacimiento;
        set
        {
            if(value > DateTime.Now)
            {
                throw new ArgumentException("FechaNacimiento cannot be in the future", nameof(FechaNacimiento));
            }

            _fechaNacimiento = value;
        }
    }

    public NivelMembresia NivelMembresia { get; set; } = NivelMembresia.Estándar;
    public List<Entities.Roles.Rol> Roles { get; set; } = [new RolVisitante()];
    public DateTime FechaRegistro { get; set; }
    public string CodigoIdentificacion { get; set; } = string.Empty;

    public T? ObtenerRol<T>()
        where T : Entities.Roles.Rol
    {
        return Roles.OfType<T>().FirstOrDefault();
    }

    public bool TieneRol<T>()
        where T : Entities.Roles.Rol
    {
        return Roles.OfType<T>().Any();
    }

    public NivelMembresia GetMembresia()
    {
        var rolVisitante = ObtenerRol<RolVisitante>();
        ValidarQueExisteRolVisitante(rolVisitante);

        return rolVisitante!.NivelMembresia;
    }

    private static void ValidarQueExisteRolVisitante(RolVisitante? rolVisitante)
    {
        if (rolVisitante == null)
        {
            throw new InvalidOperationException("El usuario no tiene rol de visitante");
        }
    }
}
