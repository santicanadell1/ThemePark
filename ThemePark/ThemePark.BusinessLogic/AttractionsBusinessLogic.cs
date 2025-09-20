using ThemePark.Domain.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;
using ThemePark.Models.Attractions;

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

    public AttractionResponseModel CreateAttraction(string nombre, string tipo, int edadMinima, int capacidadMaxima, string descripcion)
    {
        if (_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"Ya existe una atracción con el nombre '{nombre}'");
        }

        var fechaCreacion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var attraction = new Attraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion, fechaCreacion);

        _attractionRepository.Save(attraction);

        return AttractionResponseModel.FromAttraction(attraction);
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

    public CapacityInfoModel GetCapacity(string nombre)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);

        return CapacityInfoModel.FromAttraction(attraction);
    }

    public IncidentResponseModel CreateIncident(string nombre, CreateIncidentRequest request)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        var fechaIncidente = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;

        attraction.ActivarIncidencia();
        _attractionRepository.Save(attraction);

        return new IncidentResponseModel
        {
            Id = Guid.NewGuid().ToString(),
            Atraccion = nombre,
            Descripcion = request.Descripcion,
            FechaCreacion = fechaIncidente.ToString("yyyy-MM-ddTHH:mm:ss"),
            Estado = "Activa"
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

    public AttractionResponseModel UpdateAttraction(string nombre, UpdateAttractionRequest request)
    {
        if (!_attractionRepository.ExistsByName(nombre))
        {
            throw new ArgumentException($"No existe una atracción con el nombre '{nombre}'");
        }

        var attraction = _attractionRepository.GetByName(nombre);
        var fechaModificacion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;

        attraction.UpdateInfo(request.Descripcion, request.CapacidadMaxima, request.EdadMinima, fechaModificacion);
        _attractionRepository.Save(attraction);

        return AttractionResponseModel.FromAttraction(attraction);
    }
}