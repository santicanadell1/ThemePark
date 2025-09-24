namespace ThemePark.Models.Tickets;

public class TicketResponseModel
{
    public Guid Id { get; set; }
    public Guid CodigoQR { get; set; }
    public string FechaVisita { get; set; } = string.Empty;
    public string TipoEntrada { get; set; } = string.Empty;
    public Guid UsuarioId { get; set; }
    public string FechaCompra { get; set; } = string.Empty;
}
