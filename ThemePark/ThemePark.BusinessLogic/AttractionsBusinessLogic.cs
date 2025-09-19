using ThemePark.Domain.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class AttractionsBusinessLogic : IAttractionsBusinessLogic
{
    private readonly IAttractionRepository _attractionRepository;
    private readonly IDateTimeRepository _dateTimeRepository;

    public AttractionsBusinessLogic(IAttractionRepository attractionRepository, IDateTimeRepository dateTimeRepository)
    {
        _attractionRepository = attractionRepository;
        _dateTimeRepository = dateTimeRepository;
    }

    public Attraction CreateAttraction(string nombre, string tipo, int edadMinima, int capacidadMaxima, string descripcion)
    {
        if (_attractionRepository.ExistsByName(nombre))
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
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        _attractionRepository.Delete(nombre);
    }

    public object RegisterVisitByNFC(string nombre, object request)
    {
        // TODO: Implementar cuando tengamos IUserRepository para buscar usuario por codigoIdentificacion
        // TODO: Implementar cuando tengamos IVisitRepository para registrar la visita
        // TODO: Implementar validación de edad del usuario vs atracción
        // TODO: Implementar validación de aforo máximo
        // TODO: Implementar validación de incidencias activas
        // TODO: Implementar cálculo de puntos según estrategia
        throw new NotImplementedException();
    }

    public object ValidateTicketAndRegisterAccess(string nombre, object request)
    {
        throw new NotImplementedException();
    }

    public object RegisterExit(string nombre, object request)
    {
        throw new NotImplementedException();
    }

    public object GetCapacity(string nombre)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        return new
        {
            capacidadMaxima = attraction.CapacidadMaxima,
            aforoActual = attraction.AforoActual,
            espaciosDisponibles = attraction.CapacidadMaxima - attraction.AforoActual,
            porcentajeOcupacion = Math.Round((double)attraction.AforoActual / attraction.CapacidadMaxima * 100, 2)
        };
    }

    public object CreateIncident(string nombre, object request)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        var fechaIncidente = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;

        attraction.ActivarIncidencia();
        _attractionRepository.Save(attraction);

        return new
        {
            id = Guid.NewGuid().ToString(),
            atraccion = nombre,
            descripcion = "Incidencia registrada",
            fechaCreacion = fechaIncidente.ToString("yyyy-MM-ddTHH:mm:ss"),
            estado = "Activa"
        };
    }

    public void ResolveIncident(string nombre, string id)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        attraction.DesactivarIncidencia();
        _attractionRepository.Save(attraction);
    }

    public object UpdateAttraction(string nombre, object request)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        var fechaModificacion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;

        var requestDict = request.GetType().GetProperties()
            .ToDictionary(prop => prop.Name, prop => prop.GetValue(request));

        string? descripcion = requestDict.TryGetValue("descripcion", out var desc) ? desc?.ToString() : null;
        int? capacidadMaxima = requestDict.TryGetValue("capacidadMaxima", out var cap) ? (int?)cap : null;
        int? edadMinima = requestDict.TryGetValue("edadMinima", out var edad) ? (int?)edad : null;

        attraction.UpdateInfo(descripcion, capacidadMaxima, edadMinima, fechaModificacion);
        _attractionRepository.Save(attraction);

        return new
        {
            nombre = attraction.Nombre,
            tipo = attraction.Tipo,
            edadMinima = attraction.EdadMinima,
            capacidadMaxima = attraction.CapacidadMaxima,
            descripcion = attraction.Descripcion,
            fechaModificacion = attraction.FechaModificacion?.ToString("yyyy-MM-ddTHH:mm:ss")
        };
    }
}