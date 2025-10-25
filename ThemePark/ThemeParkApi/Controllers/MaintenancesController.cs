using Microsoft.AspNetCore.Mvc;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Attractions;
using ThemeParkApi.Filters;

namespace ThemeParkApi.Controllers;

[ApiController]
[ExceptionFilter]
[Route("attractions/{attractionName}/maintenances")]
public class MaintenancesController(IAttractionsBusinessLogic attractionsBusinessLogic) : ControllerBase
{
    private readonly IAttractionsBusinessLogic _attractionsBusinessLogic = attractionsBusinessLogic;

    [HttpPost]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult CreateMaintenance(string attractionName, CreateMaintenanceRequest request)
    {
        var maintenance = request.ToEntity(attractionName);

        var (maintenanceId, incidentId) = _attractionsBusinessLogic.CreatePreventiveMaintenance(maintenance);

        var (fecha, horaInicio) = request.ParseDates();
        var response = MaintenanceResponseModel.FromMaintenanceData(
            maintenanceId,
            attractionName,
            fecha,
            horaInicio,
            request.DuracionMinutos!.Value,
            request.Descripcion,
            "Programado",
            incidentId);

        return Created(string.Empty, response);
    }

    [HttpGet]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult GetMaintenances(string attractionName)
    {
        var maintenances = _attractionsBusinessLogic.GetMaintenancesByAttraction(attractionName);
        var response = MaintenanceResponseModel.FromEntities(maintenances);
        return Ok(response);
    }

    [HttpDelete("{maintenanceId}")]
    [AuthenticationFilter]
    [AuthorizationFilter("AdministradorParque")]
    public IActionResult DeleteMaintenance(string attractionName, string maintenanceId)
    {
        _attractionsBusinessLogic.CancelPreventiveMaintenance(attractionName, maintenanceId);
        return NoContent();
    }
}
