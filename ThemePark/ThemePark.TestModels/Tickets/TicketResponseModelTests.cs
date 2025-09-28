using ThemePark.Entities.Tickets;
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
        Assert.AreEqual(Guid.Empty, _response.CodigoQR);
        Assert.AreEqual(string.Empty, _response.FechaVisita);
        Assert.AreEqual(string.Empty, _response.TipoEntrada);
        Assert.AreEqual(string.Empty, _response.CodigoIdentificacionUsuario);
        Assert.AreEqual(string.Empty, _response.FechaCompra);
    }

    [TestMethod]
    public void FromEntity_WithGeneralTicket_ShouldReturnCorrectResponseModel()
    {
        var generalTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = System.DateTime.Now.AddDays(1),
            CodigoIdentificacionUsuario = "USER123",
            FechaCompra = System.DateTime.Now
        };

        var result = TicketResponseModel.FromEntity(generalTicket);

        Assert.AreEqual(generalTicket.CodigoQR, result.CodigoQR);
        Assert.AreEqual(generalTicket.FechaVisita.ToString("yyyy-MM-dd"), result.FechaVisita);
        Assert.AreEqual("general", result.TipoEntrada);
        Assert.AreEqual(generalTicket.CodigoIdentificacionUsuario, result.CodigoIdentificacionUsuario);
        Assert.AreEqual(generalTicket.FechaCompra.ToString("yyyy-MM-ddTHH:mm:ss"), result.FechaCompra);
    }

    [TestMethod]
    public void FromEntity_WithEventTicket_ShouldReturnCorrectResponseModel()
    {
        var eventTicket = new EventTicket
        {
            Id = Guid.NewGuid(),
            CodigoQR = Guid.NewGuid(),
            FechaVisita = System.DateTime.Now.AddDays(1),
            CodigoIdentificacionUsuario = "USER123",
            FechaCompra = System.DateTime.Now,
            EventoId = Guid.NewGuid()
        };

        var result = TicketResponseModel.FromEntity(eventTicket);

        Assert.AreEqual(eventTicket.CodigoQR, result.CodigoQR);
        Assert.AreEqual(eventTicket.FechaVisita.ToString("yyyy-MM-dd"), result.FechaVisita);
        Assert.AreEqual("evento", result.TipoEntrada);
        Assert.AreEqual(eventTicket.CodigoIdentificacionUsuario, result.CodigoIdentificacionUsuario);
        Assert.AreEqual(eventTicket.FechaCompra.ToString("yyyy-MM-ddTHH:mm:ss"), result.FechaCompra);
    }
}
