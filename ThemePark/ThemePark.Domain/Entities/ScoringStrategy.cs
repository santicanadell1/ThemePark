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

    private string _configuration = string.Empty;

    public string Configuration
    {
        get => _configuration;
        set
        {
            if(value == string.Empty)
            {
                throw new ArgumentException();
            }

            _configuration = value;
        }
    }

    private Configuracion _configuracionTyped = null!;

    public Configuracion ConfiguracionTyped
    {
        get => _configuracionTyped;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _configuracionTyped = value;
        }
    }

    public bool Active { get; set; } = false;

    public TipoEstrategia Type { get; set; } = TipoEstrategia.PuntuacionPorAtraccion;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public ScoringStrategy()
    {
    }

    public ScoringStrategy(string name, TipoEstrategia type, string description, string configuration)
    {
        Name = name;
        Type = type;
        Description = description;
        Configuration = configuration;
    }

    public ScoringStrategy(string name, TipoEstrategia type, string description, Configuracion configuracionTyped)
    {
        Name = name;
        Type = type;
        Description = description;
        ConfiguracionTyped = configuracionTyped;
    }
}
