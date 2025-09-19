using ThemePark.Models.Users;

namespace ThemePark.TestModels.Users;

[TestClass]
public class UserRegisterResponseTests
{
    private UserRegisterResponse _response = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _response = new UserRegisterResponse();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _response = null!;
    }

    [TestMethod]
    public void UserRegisterResponse_ShouldInitializeWithDefaultValues()
    {
        Assert.AreEqual(Guid.Empty, _response.Id);
        Assert.AreEqual(string.Empty, _response.Nombre);
        Assert.AreEqual(string.Empty, _response.Apellido);
        Assert.AreEqual(string.Empty, _response.Email);
        Assert.AreEqual(string.Empty, _response.FechaNacimiento);
        Assert.AreEqual(string.Empty, _response.NivelMembresia);
        Assert.AreEqual(string.Empty, _response.Rol);
        Assert.AreEqual(string.Empty, _response.FechaRegistro);
    }
}
