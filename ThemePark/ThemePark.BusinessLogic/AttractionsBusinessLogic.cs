using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class AttractionsBusinessLogic(IAttractionRepository attractionRepository, IDateTimeRepository dateTimeRepository, IUserRepository userRepository, IVisitRepository visitRepository) : IAttractionsBusinessLogic
{
    private readonly IAttractionRepository _attractionRepository = attractionRepository;
    private readonly IDateTimeRepository _dateTimeRepository = dateTimeRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IVisitRepository _visitRepository = visitRepository;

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

    public object RegisterVisitByNFC(string nombre, object request)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        if (attraction.TieneIncidenciaActiva)
        {
            throw new InvalidOperationException("La atracción está fuera de servicio");
        }

        if (attraction.AforoActual >= attraction.CapacidadMaxima)
        {
            throw new InvalidOperationException("La atracción ha alcanzado su capacidad máxima");
        }

        var codigoIdentificacion = request.GetType().GetProperty("CodigoIdentificacion")?.GetValue(request)?.ToString() ?? string.Empty;
        var user = _userRepository.GetByCodigoIdentificacion(codigoIdentificacion);

        var entryTime = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var edad = CalculateAge(user.FechaNacimiento, entryTime);
        if (edad < attraction.EdadMinima)
        {
            throw new InvalidOperationException($"Edad mínima requerida: {attraction.EdadMinima} años");
        }

        var existingVisit = _visitRepository.GetActiveVisitByUserAndAttraction(user.Id, nombre);
        if (existingVisit != null)
        {
            throw new InvalidOperationException("El usuario ya tiene una visita activa en esta atracción");
        }

        var visit = new Visit(user.Id, nombre, entryTime);

        _visitRepository.Save(visit);
        attraction.IncrementarAforo();
        _attractionRepository.Save(attraction);

        return visit;
    }

    public object ValidateTicketAndRegisterAccess(string nombre, object request)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        if (attraction.TieneIncidenciaActiva)
        {
            throw new InvalidOperationException("La atracción está fuera de servicio");
        }

        if (attraction.AforoActual >= attraction.CapacidadMaxima)
        {
            throw new InvalidOperationException("La atracción ha alcanzado su capacidad máxima");
        }

        var codigoIdentificacion = request.GetType().GetProperty("CodigoIdentificacion")?.GetValue(request)?.ToString() ?? string.Empty;
        var user = _userRepository.GetByCodigoIdentificacion(codigoIdentificacion);

        var entryTime = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var edad = CalculateAge(user.FechaNacimiento, entryTime);
        if (edad < attraction.EdadMinima)
        {
            throw new InvalidOperationException($"Edad mínima requerida: {attraction.EdadMinima} años");
        }

        var existingVisit = _visitRepository.GetActiveVisitByUserAndAttraction(user.Id, nombre);
        if (existingVisit != null)
        {
            throw new InvalidOperationException("El usuario ya tiene una visita activa en esta atracción");
        }

        var visit = new Visit(user.Id, nombre, entryTime);

        _visitRepository.Save(visit);
        attraction.IncrementarAforo();
        _attractionRepository.Save(attraction);

        return visit;
    }

    public object RegisterExit(string nombre, object request)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        var codigoIdentificacion = request.GetType().GetProperty("CodigoIdentificacion")?.GetValue(request)?.ToString() ?? string.Empty;
        var user = _userRepository.GetByCodigoIdentificacion(codigoIdentificacion);

        var activeVisit = _visitRepository.GetActiveVisitByUserAndAttraction(user.Id, nombre);
        if (activeVisit == null)
        {
            throw new InvalidOperationException("No se encontró una visita activa para este usuario en esta atracción");
        }

        var exitTime = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        activeVisit.MarkExit(exitTime);

        _visitRepository.Save(activeVisit);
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

    public string CreateIncident(string nombre, object request)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        attraction.ActivarIncidencia();
        _attractionRepository.Save(attraction);

        return Guid.NewGuid().ToString();
    }

    public void ResolveIncident(string nombre, string id)
    {
        if(!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        attraction.DesactivarIncidencia();
        _attractionRepository.Save(attraction);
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
        if (currentDate.Date < birthDate.AddYears(age))
        {
            age--;
        }

        return age;
    }
}
