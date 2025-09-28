using ThemePark.Entities.Tickets;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class TicketsRepository(ThemeParkDbContext context) : ITicketsRepository
{
    private readonly ThemeParkDbContext _context = context;

    public Ticket Create(Ticket ticket)
    {
        _context.Tickets.Add(ticket);
        _context.SaveChanges();
        return ticket;
    }

    public Ticket GetById(Guid id)
    {
        var ticket = _context.Tickets.FirstOrDefault(t => t.Id == id);
        if(ticket == null)
        {
            throw new ArgumentException("Ticket no encontrado", nameof(id));
        }

        return ticket;
    }

    public Ticket GetByQRCode(Guid codigoQR)
    {
        var ticket = _context.Tickets.FirstOrDefault(t => t.CodigoQR == codigoQR);
        if(ticket == null)
        {
            throw new ArgumentException("Ticket con código QR no encontrado", nameof(codigoQR));
        }

        return ticket;
    }

    public List<Ticket> GetByCodigoIdentificacionUsuario(string codigoIdentificacionUsuario)
    {
        return _context.Tickets.Where(t => t.CodigoIdentificacionUsuario == codigoIdentificacionUsuario).ToList();
    }

    public List<Ticket> GetAll()
    {
        return _context.Tickets.ToList();
    }
}
