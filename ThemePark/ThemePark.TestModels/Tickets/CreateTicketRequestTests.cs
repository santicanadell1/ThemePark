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
}
