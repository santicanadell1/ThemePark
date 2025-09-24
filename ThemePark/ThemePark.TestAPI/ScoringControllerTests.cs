using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Scoring;
using ThemeParkApi.Controllers;

namespace ThemePark.TestAPI;

[TestClass]
public class ScoringControllerTests
{
    private Mock<IRankingService> _mockRankingService = null!;
    private ScoringController _controller = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockRankingService = new Mock<IRankingService>(MockBehavior.Strict);
        _controller = new ScoringController(_mockRankingService.Object);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockRankingService.VerifyAll();
    }

    [TestMethod]
    public void GetRanking_ShouldReturnOk_WhenRankingExists()
    {
        var expectedRanking = new List<RankingResponseModel>
        {
            new RankingResponseModel
            {
                Posicion = 1,
                Usuario = new UserRankingModel
                {
                    Nombre = "Juan",
                    Apellido = "Pérez",
                    Email = "juan@email.com"
                },
                Puntos = 1250
            },
            new RankingResponseModel
            {
                Posicion = 2,
                Usuario = new UserRankingModel
                {
                    Nombre = "María",
                    Apellido = "López",
                    Email = "maria@email.com"
                },
                Puntos = 1100
            }
        };

        _mockRankingService.Setup(x => x.GetDailyRanking())
                          .Returns(expectedRanking);

        var result = _controller.GetRanking();

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = (OkObjectResult)result;
        Assert.AreEqual(200, okResult.StatusCode);

        var ranking = (List<RankingResponseModel>)okResult.Value!;
        Assert.AreEqual(2, ranking.Count);
        Assert.AreEqual(1, ranking[0].Posicion);
        Assert.AreEqual("Juan", ranking[0].Usuario.Nombre);
        Assert.AreEqual(1250, ranking[0].Puntos);

        _mockRankingService.Verify(x => x.GetDailyRanking(), Times.Once);
    }
}
