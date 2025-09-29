using ThemePark.Entities;
using ThemePark.Entities.Tickets;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class AttractionsBusinessLogic(IAttractionRepository attractionRepository, IDateTimeRepository dateTimeRepository, IUserRepository userRepository, IVisitRepository visitRepository, ITicketsRepository ticketsRepository, IIncidentRepository incidentRepository) : IAttractionsBusinessLogic
{
    private readonly IAttractionRepository _attractionRepository = attractionRepository;
    private readonly IDateTimeRepository _dateTimeRepository = dateTimeRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IVisitRepository _visitRepository = visitRepository;
    private readonly ITicketsRepository _ticketsRepository = ticketsRepository;
    private readonly IIncidentRepository _incidentRepository = incidentRepository;

    public Attraction CreateAttraction(string nombre, string tipo, int edadMinima, int capacidadMaxima, string descripcion)
    {
        if(_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"Ya existe una atracción con el nombre '{nombre}'");
        }

        var fechaCreacion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var attraction = new Attraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion, fechaCreacion);

        _attractionRepository.Save(attraction);

        return attraction;
    }

    public void DeleteAttraction(string nombre)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        _attractionRepository.Delete(nombre);
    }

    public Visit ValidateTicketAndRegisterAccess(string nombre, string tipoEntrada, string codigo)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        if(attraction.TieneIncidenciaActiva)
        {
            throw new InvalidOperationException("La atracción está fuera de servicio");
        }

        if(attraction.AforoActual >= attraction.CapacidadMaxima)
        {
            throw new InvalidOperationException("La atracción ha alcanzado su capacidad máxima");
        }

        User user;
        Ticket ticket;

        if(tipoEntrada.Equals("QR", StringComparison.OrdinalIgnoreCase))
        {
            if(!Guid.TryParse(codigo, out var qrCode))
            {
                throw new ArgumentException("Código QR inválido");
            }

            ticket = _ticketsRepository.GetByQRCode(qrCode);
            user = _userRepository.GetByCodigoIdentificacion(ticket.CodigoIdentificacionUsuario);
        }
        else if(tipoEntrada.Equals("NFC", StringComparison.OrdinalIgnoreCase))
        {
            user = _userRepository.GetByCodigoIdentificacion(codigo);
            ticket = GetValidTicketForAttraction(codigo);
        }
        else
        {
            throw new ArgumentException("Tipo de entrada debe ser 'NFC' o 'QR'");
        }

        var entryTime = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var edad = CalculateAge(user.FechaNacimiento, entryTime);
        if(edad < attraction.EdadMinima)
        {
            throw new InvalidOperationException($"Edad mínima requerida: {attraction.EdadMinima} años");
        }

        if(ticket.FechaVisita.Date != entryTime.Date)
        {
            throw new InvalidOperationException("El ticket no es válido para la fecha actual");
        }

        var existingVisit = _visitRepository.GetActiveVisitByUserAndAttraction(user.Id, nombre);
        if(existingVisit != null)
        {
            throw new InvalidOperationException("El usuario ya tiene una visita activa en esta atracción");
        }

        var visit = new Visit(user.Id, nombre, entryTime);

        _visitRepository.Save(visit);
        attraction.IncrementarAforo();
        _attractionRepository.Save(attraction);

        return visit;
    }

    public Visit RegisterExit(string nombre, string tipoEntrada, string codigo)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        User user;

        if(tipoEntrada.Equals("QR", StringComparison.OrdinalIgnoreCase))
        {
            if(!Guid.TryParse(codigo, out var qrCode))
            {
                throw new ArgumentException("Código QR inválido");
            }

            var ticket = _ticketsRepository.GetByQRCode(qrCode);
            user = _userRepository.GetByCodigoIdentificacion(ticket.CodigoIdentificacionUsuario);
        }
        else if(tipoEntrada.Equals("NFC", StringComparison.OrdinalIgnoreCase))
        {
            user = _userRepository.GetByCodigoIdentificacion(codigo);
        }
        else
        {
            throw new ArgumentException("Tipo de entrada debe ser 'NFC' o 'QR'");
        }

        var activeVisit = _visitRepository.GetActiveVisitByUserAndAttraction(user.Id, nombre);
        if(activeVisit == null)
        {
            throw new InvalidOperationException("No se encontró una visita activa para este usuario en esta atracción");
        }

        var exitTime = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        activeVisit.MarkExit(exitTime);

        _visitRepository.Update(activeVisit);
        attraction.DecrementarAforo();
        _attractionRepository.Save(attraction);

        return activeVisit;
    }

    public Attraction GetCapacity(string nombre)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        return attraction;
    }

    public string CreateIncident(string nombre, string descripcion)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var activeIncidents = _incidentRepository.GetActiveByAttractionName(nombre);
        if(activeIncidents.Any())
        {
            throw new InvalidOperationException("Ya existe una incidencia activa para esta atracción");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        var fechaCreacion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var incident = new Incident(nombre, descripcion, fechaCreacion);

        attraction.ActivarIncidencia();
        _attractionRepository.Save(attraction);
        _incidentRepository.Save(incident);

        return incident.Id.ToString();
    }

    public void ResolveIncident(string nombre, string id)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        var incidentId = Guid.Parse(id);
        var incident = _incidentRepository.GetById(incidentId);
        var fechaResolucion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;

        incident.Resolve(fechaResolucion);
        attraction.DesactivarIncidencia();

        _attractionRepository.Save(attraction);
        _incidentRepository.Update(incident);
    }

    public Attraction UpdateAttraction(string nombre, string descripcion, int? capacidadMaxima, int? edadMinima)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        var fechaModificacion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;

        attraction.UpdateInfo(descripcion, capacidadMaxima, edadMinima, fechaModificacion);
        _attractionRepository.Save(attraction);

        return attraction;
    }

    private static int CalculateAge(DateTime birthDate, DateTime currentDate)
    {
        var age = currentDate.Year - birthDate.Year;
        if(currentDate.Date < birthDate.AddYears(age))
        {
            age--;
        }

        return age;
    }

    private Ticket GetValidTicketForAttraction(string codigoIdentificacionUsuario)
    {
        var userTickets = _ticketsRepository.GetByCodigoIdentificacionUsuario(codigoIdentificacionUsuario);
        var today = (_dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now).Date;

        var validTickets = userTickets.Where(t => t.FechaVisita.Date == today).ToList();

        if(!validTickets.Any())
        {
            throw new InvalidOperationException("El usuario no tiene tickets válidos para la fecha actual");
        }

        foreach(var ticket in validTickets)
        {
            if(ticket is GeneralTicket)
            {
                return ticket;
            }
        }

        throw new InvalidOperationException("El usuario no tiene un ticket válido para esta atracción");
    }

    public Dictionary<string, int> GetUsageReport(DateTime fechaInicio, DateTime fechaFin)
    {
        var visits = _visitRepository.GetVisitsByDateRange(fechaInicio, fechaFin);
        return visits
            .GroupBy(v => v.AttractionName)
            .ToDictionary(g => g.Key, g => g.Count());
    }
}
