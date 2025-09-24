namespace ThemePark.Entities.Tickets;

public abstract class Ticket
{
    public Guid Id { get; set; }
    public Guid CodigoQR { get; set; }
    private DateTime _fechaVisita;
    public DateTime FechaVisita
    {
        get => _fechaVisita;
        set
        {
            if(value.Date < DateTime.Now.Date)
            {
                throw new ArgumentException("FechaVisita no puede estar en el pasado");
            }

            _fechaVisita = value;
        }
    }

    private Guid _usuarioId;
    public Guid UsuarioId
    {
        get => _usuarioId;
        set
        {
            if(value == Guid.Empty)
            {
                throw new ArgumentException("UsuarioId no puede estar vacío");
            }

            _usuarioId = value;
        }
    }

    public DateTime FechaCompra { get; set; }
}
