using Microsoft.VisualStudio.TestTools.UnitTesting;
using ScoringStrategyPlugins;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace PluginsTests;

[TestClass]
public class PuntuacionPorHoraAlgorithmTests
{
    [TestMethod]
    public void PuntuacionPorHoraAlgorithm_ShouldImplementIScoringAlgorithm()
    {
        var algorithm = new PuntuacionPorHoraAlgorithm();
        Assert.IsInstanceOfType(algorithm, typeof(IScoringAlgorithm));
    }

    [TestMethod]
    public void CalculatePoints_ShouldApplyHourMultiplierToBasePoints()
    {
        var algorithm = new PuntuacionPorHoraAlgorithm();
        var multipliers = new Dictionary<int, double>
        {
            { 18, 2.0 },
            { 19, 2.5 }
        };
        var config = new ConfiguracionPorHora(multipliers);

        var visitTime = new DateTime(2024, 10, 24, 18, 30, 0);
        var attraction = new Attraction("Montaña Rusa", ThemePark.Enums.TipoAtraccion.MontañaRusa, 12, 50, "Descripción", DateTime.Now, 100);
        var visit = new Visit(Guid.NewGuid(), attraction, visitTime);
        var userVisits = new List<Visit>();

        var points = algorithm.CalculatePoints(visit, config, userVisits);

        Assert.AreEqual(200, points);
    }
}
