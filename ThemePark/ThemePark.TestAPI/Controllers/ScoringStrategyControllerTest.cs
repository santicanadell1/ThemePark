using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using ThemePark.IBusinessLogic.Services;
using ThemePark.Models.DTOs.ScoringStrategy;
using ThemeParkApi.Controllers;

namespace ThemePark.TestAPI.Controllers;

[TestClass]
public class ScoringStrategyControllerTest
{
    private Mock<IScoringStrategyService> _mockService = null!;
    private ScoringStrategyController _controller = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockService = new Mock<IScoringStrategyService>(MockBehavior.Strict);
        _controller = new ScoringStrategyController(_mockService.Object);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockService.VerifyAll();
    }

    [TestMethod]
    public void GetStrategies_Should_Return_OkResult_With_All_Strategies()
    {
        // Arrange
        var expectedStrategies = new List<ScoringStrategyDto>
        {
            new ScoringStrategyDto
            {
                Name = "PuntuacionPorAtraccion",
                Description = "Otorga puntos fijos por tipo de atracción",
                Active = true
            },
            new ScoringStrategyDto
            {
                Name = "PuntuacionCombo",
                Description = "Bonifica cadenas de atracciones diferentes",
                Active = false
            }
        };

        _mockService.Setup(x => x.GetAllStrategies())
            .Returns(expectedStrategies);

        // Act
        var result = _controller.GetStrategies();

        // Assert
        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedStrategies, okResult.Value);
    }
}
