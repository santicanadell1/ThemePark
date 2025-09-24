namespace ThemePark.Entities;

public abstract class Ticket
{
    public Guid Id { get; set; }
    public Guid CodigoQR { get; set; }
    public DateTime FechaVisita { get; set; }
    public Guid UsuarioId { get; set; }
    public DateTime FechaCompra { get; set; }
}