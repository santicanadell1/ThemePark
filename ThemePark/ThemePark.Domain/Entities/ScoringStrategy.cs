using ThemePark.Enums;

namespace ThemePark.Entities;

public class ScoringStrategy
{
    public Guid Id { get; set; } = Guid.Empty;

    private string _name = string.Empty;

    public string Name
    {
        get => _name;
        set
        {
            if(value == string.Empty)
            {
                throw new ArgumentException();
            }

            _name = value;
        }
    }

    private string _description = string.Empty;

    public string Description
    {
        get => _description;
        set
        {
            if(value == string.Empty)
            {
                throw new ArgumentException();
            }

            _description = value;
        }
    }

    private Configuracion? _configuration = null;

    public Configuracion? Configuration
    {
        get => _configuration;
        set
        {
            if(value == null)
            {
                throw new ArgumentException();
            }

            _configuration = value;
        }
    }

    public bool Active { get; set; } = false;

    public TipoEstrategia Type { get; set; } = TipoEstrategia.PuntuacionPorAtraccion;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public ScoringStrategy()
    {
    }

    [Obsolete("Use constructor with Configuracion object instead")]
    public ScoringStrategy(string name, TipoEstrategia type, string description, string legacyConfig)
    {
        Name = name;
        Type = type;
        Description = description;

        // Constructor legacy - temporalmente sin configuración
        _configuration = null;
    }

    public ScoringStrategy(string name, TipoEstrategia type, string description, Configuracion configuration)
    {
        Name = name;
        Type = type;
        Description = description;
        Configuration = configuration;
    }
}
