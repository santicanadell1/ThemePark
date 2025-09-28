using ThemePark.Entities;
using ThemePark.IBusinessLogic;

namespace ThemePark.TestBusinessLogic.Algorithms;

[TestClass]
public class IScoringAlgorithmTests
{
    [TestMethod]
    public void IScoringAlgorithm_ShouldHaveCalculatePointsMethod()
    {
        var algorithmType = typeof(IScoringAlgorithm);
        var calculatePointsMethod = algorithmType.GetMethod("CalculatePoints", new[] { typeof(Visit), typeof(string), typeof(List<Visit>) });
        Assert.IsNotNull(calculatePointsMethod, "IScoringAlgorithm should have CalculatePoints method with string configuration");
        Assert.AreEqual(typeof(int), calculatePointsMethod.ReturnType, "CalculatePoints should return int");

        var parameters = calculatePointsMethod.GetParameters();
        Assert.AreEqual(3, parameters.Length, "CalculatePoints should have 3 parameters");
        Assert.AreEqual(typeof(Visit), parameters[0].ParameterType, "First parameter should be Visit");
        Assert.AreEqual(typeof(string), parameters[1].ParameterType, "Second parameter should be string (configuration)");
        Assert.AreEqual(typeof(List<Visit>), parameters[2].ParameterType, "Third parameter should be List<Visit>");
    }

    [TestMethod]
    public void IScoringAlgorithm_ShouldHaveCalculatePointsMethodWithConfiguracion()
    {
        var algorithmType = typeof(IScoringAlgorithm);
        var calculatePointsMethod = algorithmType.GetMethod("CalculatePoints", new[] { typeof(Visit), typeof(Configuracion), typeof(List<Visit>) });
        Assert.IsNotNull(calculatePointsMethod, "IScoringAlgorithm should have CalculatePoints method with Configuracion");
        Assert.AreEqual(typeof(int), calculatePointsMethod.ReturnType, "CalculatePoints should return int");

        var parameters = calculatePointsMethod.GetParameters();
        Assert.AreEqual(3, parameters.Length, "CalculatePoints should have 3 parameters");
        Assert.AreEqual(typeof(Visit), parameters[0].ParameterType, "First parameter should be Visit");
        Assert.AreEqual(typeof(Configuracion), parameters[1].ParameterType, "Second parameter should be Configuracion");
        Assert.AreEqual(typeof(List<Visit>), parameters[2].ParameterType, "Third parameter should be List<Visit>");
    }
}
