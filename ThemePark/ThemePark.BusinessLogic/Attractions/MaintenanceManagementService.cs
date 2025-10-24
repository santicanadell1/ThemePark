using ThemePark.Entities;
using ThemePark.IBusinessLogic.Exceptions;
using ThemePark.IDataAccess;
using ThemePark.IDataAccess.Exceptions;

namespace ThemePark.BusinessLogic.Attractions;

public class MaintenanceManagementService(
    IAttractionRepository attractionRepository,
    IMaintenanceRepository maintenanceRepository,
    IIncidentRepository incidentRepository,
    IDateTimeRepository dateTimeRepository) : IMaintenanceManagementService
{
    private readonly IAttractionRepository _attractionRepository = attractionRepository;
    private readonly IMaintenanceRepository _maintenanceRepository = maintenanceRepository;
    private readonly IIncidentRepository _incidentRepository = incidentRepository;
    private readonly IDateTimeRepository _dateTimeRepository = dateTimeRepository;

    public (string MaintenanceId, string IncidentId) CreatePreventiveMaintenance(string attractionName, DateTime fecha, TimeSpan horaInicio, int duracionMinutos, string descripcion)
    {
        if(!_attractionRepository.ExistsByName(attractionName))
        {
            throw new AttractionNotFoundException(attractionName);
        }

        var attraction = _attractionRepository.GetByName(attractionName);
        var fechaCreacion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var incident = new Incident(attractionName, descripcion, fechaCreacion);

        attraction.ActivarIncidencia();
        _attractionRepository.Save(attraction);
        _incidentRepository.Save(incident);

        var maintenance = new Maintenance(attractionName, fecha, horaInicio, duracionMinutos, descripcion, incident.Id);
        _maintenanceRepository.Save(maintenance);

        return (maintenance.Id.ToString(), incident.Id.ToString());
    }

    public List<object> GetMaintenancesByAttraction(string attractionName)
    {
        var maintenances = _maintenanceRepository.GetByAttractionName(attractionName);
        return maintenances.Cast<object>().ToList();
    }

    public void CancelPreventiveMaintenance(string attractionName, string maintenanceId)
    {
        if(!_attractionRepository.ExistsByName(attractionName))
        {
            throw new AttractionNotFoundException(attractionName);
        }

        var attraction = _attractionRepository.GetByName(attractionName);
        var maintenanceGuid = Guid.Parse(maintenanceId);
        var maintenance = _maintenanceRepository.GetById(maintenanceGuid);

        if(maintenance == null)
        {
            throw BusinessLogicException.MaintenanceNotFound(maintenanceId);
        }

        var fechaResolucion = _dateTimeRepository.GetCurrentDateTime() ?? DateTime.Now;
        var incident = _incidentRepository.GetById(maintenance.IncidentId);
        incident.Resolve(fechaResolucion);
        attraction.DesactivarIncidencia();

        _attractionRepository.Save(attraction);
        _incidentRepository.Update(incident);
        _maintenanceRepository.Delete(maintenanceGuid);
    }
}
