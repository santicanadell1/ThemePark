namespace ThemePark.Entities;

public abstract class Ticket
{
    public Guid Id { get; set; }
    public Guid CodigoQR { get; set; }
    public DateTime FechaVisita { get; set; }
    private Guid _usuarioId;
    public Guid UsuarioId
    {
        get => _usuarioId;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("UsuarioId no puede estar vacío");
            }

            _usuarioId = value;
        }
    }

    public DateTime FechaCompra { get; set; }
}