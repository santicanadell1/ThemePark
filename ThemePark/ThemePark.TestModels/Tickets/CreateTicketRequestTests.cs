using ThemePark.Entities.Tickets;
using ThemePark.Models.Tickets;

namespace ThemePark.TestModels.Tickets;

[TestClass]
public class CreateTicketRequestTests
{
    private CreateTicketRequest _request = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _request = new CreateTicketRequest();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _request = null!;
    }

    [TestMethod]
    public void CreateTicketRequest_ShouldInitializeWithEmptyProperties()
    {
        Assert.AreEqual(string.Empty, _request.FechaVisita);
        Assert.AreEqual(string.Empty, _request.TipoEntrada);
        Assert.IsNull(_request.EventoId);
    }

    [TestMethod]
    public void ToEntity_WithGeneralTicketType_ShouldReturnGeneralTicket()
    {
        var fechaFutura = System.DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
        var usuarioId = Guid.NewGuid();

        _request.FechaVisita = fechaFutura;
        _request.TipoEntrada = "general";
        _request.CodigoIdentificacionUsuario = "USER123";

        var result = _request.ToEntity();

        Assert.IsInstanceOfType(result, typeof(GeneralTicket));
        Assert.AreEqual(System.DateTime.Parse(fechaFutura), result.FechaVisita);
        Assert.AreEqual("USER123", result.CodigoIdentificacionUsuario);
        Assert.AreNotEqual(Guid.Empty, result.Id);
        Assert.AreNotEqual(Guid.Empty, result.CodigoQR);
    }

    [TestMethod]
    public void ToEntity_WithEventTicketType_ShouldReturnEventTicket()
    {
        var fechaFutura = System.DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
        var usuarioId = Guid.NewGuid();
        var eventoId = Guid.NewGuid();

        _request.FechaVisita = fechaFutura;
        _request.TipoEntrada = "evento";
        _request.EventoId = eventoId;
        _request.CodigoIdentificacionUsuario = "USER456";

        var result = _request.ToEntity();

        Assert.IsInstanceOfType(result, typeof(EventTicket));
        var eventTicket = (EventTicket)result;
        Assert.AreEqual(System.DateTime.Parse(fechaFutura), eventTicket.FechaVisita);
        Assert.AreEqual("USER456", eventTicket.CodigoIdentificacionUsuario);
        Assert.AreEqual(eventoId, eventTicket.EventoId);
        Assert.AreNotEqual(Guid.Empty, eventTicket.Id);
        Assert.AreNotEqual(Guid.Empty, eventTicket.CodigoQR);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void ToEntity_WithInvalidTicketType_ShouldThrowArgumentException()
    {
        var fechaFutura = System.DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
        var usuarioId = Guid.NewGuid();

        _request.FechaVisita = fechaFutura;
        _request.TipoEntrada = "invalido";
        _request.CodigoIdentificacionUsuario = "USER789";

        _request.ToEntity();
    }
}
