using ThemePark.Entities.Tickets;

namespace ThemePark.IDataAccess;

public interface ITicketsRepository
{
    Ticket Create(Ticket ticket);
    Ticket GetById(Guid id);
    Ticket GetByQRCode(Guid codigoQR);
    List<Ticket> GetByUserId(Guid usuarioId);
    List<Ticket> GetAll();
}
