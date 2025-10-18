using ThemePark.Entities;
using ThemePark.Enums;

namespace ThemePark.TestDomain;

[TestClass]
public class RewardTests
{
    [TestMethod]
    public void Reward_Constructor_ShouldCreateReward_WhenValidParametersProvided()
    {
        var nombre = "Entrada VIP";
        var descripcion = "Acceso prioritario a todas las atracciones";
        var costoPuntos = 500;
        var cantidadDisponible = 10;
        NivelMembresia? nivelMembresiaRequerido = NivelMembresia.Premium;

        var reward = new Reward(nombre, descripcion, costoPuntos, cantidadDisponible, nivelMembresiaRequerido);

        Assert.AreEqual(nombre, reward.Nombre);
        Assert.AreEqual(descripcion, reward.Descripcion);
        Assert.AreEqual(costoPuntos, reward.CostoPuntos);
        Assert.AreEqual(cantidadDisponible, reward.CantidadDisponible);
        Assert.AreEqual(nivelMembresiaRequerido, reward.NivelMembresiaRequerido);
        Assert.IsTrue(reward.Activa);
        Assert.IsTrue((DateTime.Now - reward.FechaCreacion).TotalSeconds < 2);
    }
}
