using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Attractions;
using ThemeParkApi.Controllers;

namespace ThemePark.TestAPI;

[TestClass]
public class MaintenancesControllerTests
{
    private Mock<IAttractionsBusinessLogic> _mockAttractionsBusinessLogic = null!;
    private MaintenancesController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAttractionsBusinessLogic = new Mock<IAttractionsBusinessLogic>(MockBehavior.Strict);
        _controller = new MaintenancesController(_mockAttractionsBusinessLogic.Object);
    }

    [TestMethod]
    public void CreateMaintenance_ShouldReturnCreated_WhenValidRequestProvided()
    {
        var attractionName = "Montaña Rusa T-Rex";
        var request = new CreateMaintenanceRequest
        {
            Fecha = "2025-11-01",
            HoraInicio = "09:00",
            DuracionMinutos = 120,
            Descripcion = "Mantenimiento preventivo del sistema de frenos"
        };

        var expectedMaintenanceId = Guid.NewGuid().ToString();
        var expectedIncidentId = Guid.NewGuid().ToString();

        _mockAttractionsBusinessLogic
            .Setup(x => x.CreatePreventiveMaintenance(
                attractionName,
                It.IsAny<DateTime>(),
                It.IsAny<TimeSpan>(),
                request.DuracionMinutos!.Value,
                request.Descripcion))
            .Returns((expectedMaintenanceId, expectedIncidentId));

        var result = _controller.CreateMaintenance(attractionName, request);

        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = (CreatedResult)result;
        var response = createdResult.Value as MaintenanceResponseModel;
        Assert.IsNotNull(response);
        Assert.AreEqual(expectedMaintenanceId, response.Id);
    }

    [TestMethod]
    public void GetMaintenances_ShouldReturnOk_WhenMaintenancesExist()
    {
        var attractionName = "Montaña Rusa T-Rex";
        var maintenances = new List<MaintenanceResponseModel>
        {
            MaintenanceResponseModel.FromMaintenanceData(
                Guid.NewGuid().ToString(),
                attractionName,
                new System.DateTime(2025, 11, 1),
                new System.TimeSpan(9, 0, 0),
                120,
                "Mantenimiento preventivo",
                "Programado",
                Guid.NewGuid().ToString())
        };

        _mockAttractionsBusinessLogic
            .Setup(x => x.GetMaintenancesByAttraction(attractionName))
            .Returns(maintenances);

        var result = _controller.GetMaintenances(attractionName);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = (OkObjectResult)result;
        var response = okResult.Value as List<MaintenanceResponseModel>;
        Assert.IsNotNull(response);
        Assert.AreEqual(1, response.Count);
    }
}
