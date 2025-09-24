namespace ThemePark.Models.Tickets;

public class CreateTicketRequest
{
    public string FechaVisita { get; set; } = string.Empty;
    public string TipoEntrada { get; set; } = string.Empty;
    public Guid? EventoId { get; set; }
}
