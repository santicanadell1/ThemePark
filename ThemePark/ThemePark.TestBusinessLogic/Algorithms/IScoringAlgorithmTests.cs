using ThemePark.BusinessLogic.ScoringStrategy;
using ThemePark.Entities;

namespace ThemePark.TestBusinessLogic.Algorithms;

[TestClass]
public class IScoringAlgorithmTests
{
    [TestMethod]
    public void IScoringAlgorithm_ShouldHaveCalculatePointsMethod()
    {
        // Arrange & Act
        var algorithmType = typeof(IScoringAlgorithm);
        var calculatePointsMethod = algorithmType.GetMethod("CalculatePoints");

        // Assert
        Assert.IsNotNull(calculatePointsMethod, "IScoringAlgorithm should have CalculatePoints method");
        Assert.AreEqual(typeof(int), calculatePointsMethod.ReturnType, "CalculatePoints should return int");

        var parameters = calculatePointsMethod.GetParameters();
        Assert.AreEqual(3, parameters.Length, "CalculatePoints should have 3 parameters");
        Assert.AreEqual(typeof(Visit), parameters[0].ParameterType, "First parameter should be Visit");
        Assert.AreEqual(typeof(string), parameters[1].ParameterType, "Second parameter should be string (configuration)");
        Assert.AreEqual(typeof(List<Visit>), parameters[2].ParameterType, "Third parameter should be List<Visit>");
    }
}
