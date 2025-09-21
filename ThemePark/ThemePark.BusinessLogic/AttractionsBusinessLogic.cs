using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class AttractionsBusinessLogic(IAttractionRepository attractionRepository, IDateTimeRepository dateTimeRepository, IUserRepository userRepository, IVisitRepository visitRepository) : IAttractionsBusinessLogic
{
    private readonly IAttractionRepository _attractionRepository = attractionRepository;
    private readonly IDateTimeRepository _dateTimeRepository = dateTimeRepository;
#pragma warning disable CA1823
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IVisitRepository _visitRepository = visitRepository;
#pragma warning restore CA1823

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
}
