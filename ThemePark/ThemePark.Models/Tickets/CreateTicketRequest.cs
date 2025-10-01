using ThemePark.Entities.Tickets;
using ThemePark.Exceptions;

namespace ThemePark.Models.Tickets;

public class CreateTicketRequest
{
    public string FechaVisita { get; set; } = string.Empty;
    public string TipoEntrada { get; set; } = string.Empty;
    public Guid? EventoId { get; set; }
    public string CodigoIdentificacionUsuario { get; set; } = string.Empty;

    public Ticket ToEntity()
    {
        var fechaVisita = System.DateTime.Parse(FechaVisita);

        if(TipoEntrada == "general")
        {
            return new GeneralTicket
            {
                Id = Guid.NewGuid(),
                CodigoQR = Guid.NewGuid(),
                FechaVisita = fechaVisita,
                CodigoIdentificacionUsuario = CodigoIdentificacionUsuario,
                FechaCompra = System.DateTime.Now
            };
        }
        else if(TipoEntrada == "evento" && EventoId.HasValue)
        {
            return new EventTicket
            {
                Id = Guid.NewGuid(),
                CodigoQR = Guid.NewGuid(),
                FechaVisita = fechaVisita,
                CodigoIdentificacionUsuario = CodigoIdentificacionUsuario,
                FechaCompra = System.DateTime.Now,
                EventoId = EventoId.Value
            };
        }

        throw new InvalidTicketException("el 'tipoEntrada' debe ser 'general' o 'evento'");
    }
}
