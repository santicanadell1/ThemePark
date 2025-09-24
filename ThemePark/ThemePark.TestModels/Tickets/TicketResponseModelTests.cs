using ThemePark.Models.Tickets;

namespace ThemePark.TestModels.Tickets;

[TestClass]
public class TicketResponseModelTests
{
    private TicketResponseModel _response = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _response = new TicketResponseModel();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _response = null!;
    }

    [TestMethod]
    public void TicketResponseModel_ShouldInitializeWithEmptyProperties()
    {
        Assert.AreEqual(Guid.Empty, _response.Id);
        Assert.AreEqual(Guid.Empty, _response.CodigoQR);
        Assert.AreEqual(string.Empty, _response.FechaVisita);
        Assert.AreEqual(string.Empty, _response.TipoEntrada);
        Assert.AreEqual(Guid.Empty, _response.UsuarioId);
        Assert.AreEqual(string.Empty, _response.FechaCompra);
    }
}
