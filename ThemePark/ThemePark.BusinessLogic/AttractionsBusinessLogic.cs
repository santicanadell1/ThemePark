using ThemePark.Entities;
using ThemePark.Entities.Tickets;
using ThemePark.Enums;
using ThemePark.IBusinessLogic;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class AttractionsBusinessLogic(
    IAttractionRepository attractionRepository,
    IDateTimeRepository dateTimeRepository,
    IUserRepository userRepository,
    IVisitRepository visitRepository,
    ITicketsRepository ticketsRepository,
    IIncidentRepository incidentRepository,
    IScoringStrategyRepository scoringStrategyRepository,
    IScoringAlgorithmFactory algorithmFactory) : IAttractionsBusinessLogic
{
    private readonly IAttractionRepository _attractionRepository = attractionRepository;
    private readonly IDateTimeRepository _dateTimeRepository = dateTimeRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IVisitRepository _visitRepository = visitRepository;
    private readonly ITicketsRepository _ticketsRepository = ticketsRepository;
    private readonly IIncidentRepository _incidentRepository = incidentRepository;
    private readonly IScoringStrategyRepository _scoringStrategyRepository = scoringStrategyRepository;
    private readonly IScoringAlgorithmFactory _algorithmFactory = algorithmFactory;

    public Attraction CreateAttraction(string nombre, int tipo, int edadMinima, int capacidadMaxima, string descripcion)
    {
        if(_attractionRepository.ExistsByName(nombre))
        {
            throw BusinessLogicException.AttractionAlreadyExists(nombre);
        }

        if(!Enum.IsDefined(typeof(TipoAtraccion), tipo))
        {
            throw BusinessLogicException.InvalidAttractionType(tipo.ToString());
        }

        var tipoAtraccion = (TipoAtraccion)tipo;
        var fechaCreacion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var attraction = new Attraction(nombre, tipoAtraccion, edadMinima, capacidadMaxima, descripcion, fechaCreacion);

        _attractionRepository.Save(attraction);

        return attraction;
    }

    public void DeleteAttraction(string nombre)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw BusinessLogicException.AttractionNotFound(nombre);
        }

        _attractionRepository.Delete(nombre);
    }

    public Visit ValidateTicketAndRegisterAccess(string nombre, string tipoEntrada, string codigo)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw BusinessLogicException.AttractionNotFound(nombre);
        }

        var attraction = _attractionRepository.GetByName(nombre);

        if(attraction.TieneIncidenciaActiva)
        {
            throw BusinessLogicException.AttractionOutOfService();
        }

        if(attraction.AforoActual >= attraction.CapacidadMaxima)
        {
            throw BusinessLogicException.AttractionCapacityReached();
        }

        User user;
        Ticket ticket;

        if(tipoEntrada.Equals("QR", StringComparison.OrdinalIgnoreCase))
        {
            if(!Guid.TryParse(codigo, out var qrCode))
            {
                throw BusinessLogicException.InvalidQRCode();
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
            throw BusinessLogicException.InvalidEntryType();
        }

        var entryTime = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var edad = CalculateAge(user.FechaNacimiento, entryTime);
        if(edad < attraction.EdadMinima)
        {
            throw new AgeLimitException(attraction.Nombre, attraction.EdadMinima, edad);
        }

        if(ticket.FechaVisita.Date < entryTime.Date)
        {
            throw new ExpiredTicketException(ticket.CodigoQR.ToString(), ticket.FechaVisita);
        }

        if(ticket.FechaVisita.Date != entryTime.Date)
        {
            throw new TicketNotValidForDateException(ticket.CodigoQR.ToString(), ticket.FechaVisita, entryTime);
        }

        var existingVisit = _visitRepository.GetActiveVisitByUserAndAttraction(user.Id, nombre);
        if(existingVisit != null)
        {
            throw new VisitAlreadyActiveException(attraction.Nombre);
        }

        // Calcular puntos con estrategia activa
        var points = 0;
        var activeStrategy = _scoringStrategyRepository.GetActiveStrategy();

        if(activeStrategy != null)
        {
            var algorithm = _algorithmFactory.CreateAlgorithm(activeStrategy.Type);
            var userVisitsToday = _visitRepository.GetVisitsByUserAndDate(user.Id, entryTime.Date);
            var tempVisit = new Visit(user.Id, attraction, entryTime);
            points = algorithm.CalculatePoints(tempVisit, activeStrategy.ConfiguracionTyped, userVisitsToday);
        }

        var visit = new Visit(user.Id, nombre, entryTime, points);

        _visitRepository.Save(visit);
        attraction.IncrementarAforo();
        _attractionRepository.Save(attraction);

        return visit;
    }

    public Visit RegisterExit(string nombre, string tipoEntrada, string codigo)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw BusinessLogicException.AttractionNotFound(nombre);
        }

        var attraction = _attractionRepository.GetByName(nombre);

        User user;

        if(tipoEntrada.Equals("QR", StringComparison.OrdinalIgnoreCase))
        {
            if(!Guid.TryParse(codigo, out var qrCode))
            {
                throw BusinessLogicException.InvalidQRCode();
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
            throw BusinessLogicException.InvalidEntryType();
        }

        var activeVisit = _visitRepository.GetActiveVisitByUserAndAttraction(user.Id, nombre);
        if(activeVisit == null)
        {
            throw new NoActiveVisitException(attraction.Nombre, user.CodigoIdentificacion);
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
            throw BusinessLogicException.AttractionNotFound(nombre);
        }

        var attraction = _attractionRepository.GetByName(nombre);

        return attraction;
    }

    public string CreateIncident(string nombre, string descripcion)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw BusinessLogicException.AttractionNotFound(nombre);
        }

        var activeIncidents = _incidentRepository.GetActiveByAttractionName(nombre);
        if(activeIncidents.Any())
        {
            throw BusinessLogicException.ActiveIncidentAlreadyExists(nombre);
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
            throw BusinessLogicException.AttractionNotFound(nombre);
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
            throw BusinessLogicException.AttractionNotFound(nombre);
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
            throw BusinessLogicException.NoValidTickets();
        }

        foreach(var ticket in validTickets)
        {
            if(ticket is GeneralTicket)
            {
                return ticket;
            }
        }

        throw new WrongAttractionException("la atracción solicitada");
    }

    public Dictionary<string, int> GetUsageReport(DateTime fechaInicio, DateTime fechaFin)
    {
        if(fechaInicio > fechaFin)
        {
            throw BusinessLogicException.InvalidDateRange();
        }

        var visits = _visitRepository.GetVisitsByDateRange(fechaInicio, fechaFin);
        return visits
            .GroupBy(v => v.AttractionName)
            .ToDictionary(g => g.Key, g => g.Count());
    }
}
