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
        // Arrange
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

        // Act
        var result = _controller.CreateMaintenance(attractionName, request);

        // Assert
        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        var createdResult = (CreatedResult)result;
        Assert.IsNotNull(createdResult.Value);

        var response = createdResult.Value as MaintenanceResponseModel;
        Assert.IsNotNull(response);
        Assert.AreEqual(expectedMaintenanceId, response.Id);
        Assert.AreEqual(attractionName, response.Atraccion);
        Assert.AreEqual(request.Descripcion, response.Descripcion);
        Assert.AreEqual(request.DuracionMinutos, response.DuracionMinutos);
        Assert.AreEqual(expectedIncidentId, response.IncidentId);
    }
}