using ThemePark.Entities.Tickets;

namespace ThemePark.Models.Tickets;

public class TicketResponseModel
{
    public Guid Id { get; set; }
    public Guid CodigoQR { get; set; }
    public string FechaVisita { get; set; } = string.Empty;
    public string TipoEntrada { get; set; } = string.Empty;
    public Guid UsuarioId { get; set; }
    public string FechaCompra { get; set; } = string.Empty;

    public static TicketResponseModel FromEntity(Ticket ticket)
    {
        var tipoEntrada = ticket switch
        {
            GeneralTicket => "general",
            EventTicket => "evento",
            _ => "general"
        };

        return new TicketResponseModel
        {
            Id = ticket.Id,
            CodigoQR = ticket.CodigoQR,
            FechaVisita = ticket.FechaVisita.ToString("yyyy-MM-dd"),
            TipoEntrada = tipoEntrada,
            UsuarioId = ticket.UsuarioId,
            FechaCompra = ticket.FechaCompra.ToString("yyyy-MM-ddTHH:mm:ss")
        };
    }
}
