using ThemePark.Entities;

namespace ThemePark.TestDomain;

[TestClass]
public class RewardExchangeTests
{
    [TestMethod]
    public void RewardExchange_Constructor_ShouldCreate_WhenValidParametersProvided()
    {
        var rewardId = 1;
        var userId = Guid.NewGuid();
        var puntosDescontados = 500;
        var puntosRestantesUsuario = 1000;

        var exchange = new RewardExchange(rewardId, userId, puntosDescontados, puntosRestantesUsuario);

        Assert.AreEqual(rewardId, exchange.RewardId);
        Assert.AreEqual(userId, exchange.UserId);
        Assert.AreEqual(puntosDescontados, exchange.PuntosDescontados);
        Assert.AreEqual(puntosRestantesUsuario, exchange.PuntosRestantesUsuario);
        Assert.AreEqual("Confirmado", exchange.Estado);
        Assert.IsTrue((DateTime.Now - exchange.FechaCanje).TotalSeconds < 2);
    }
}
