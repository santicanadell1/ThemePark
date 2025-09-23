namespace ThemePark.Entities;

public class Event
{
    private Guid _id;
    private string _name = string.Empty;

    public Guid Id
    {
        get => _id;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El Id no puede ser un Guid vacío", nameof(Id));
            }

            _id = value;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be null, empty or whitespace", nameof(Name));
            }

            _name = value;
        }
    }

    private DateTime _fecha;

    public DateTime Fecha
    {
        get => _fecha;
        set
        {
            if (value < DateTime.Now.Date)
            {
                throw new ArgumentException("Fecha cannot be in the past", nameof(Fecha));
            }

            _fecha = value;
        }
    }

    public TimeSpan Hora { get; set; }

    public int Aforo { get; set; }

    public decimal CostoAdicional { get; set; }

    public List<Attraction> Atracciones { get; set; } = new List<Attraction>();
}