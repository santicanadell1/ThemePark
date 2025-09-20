using ThemePark.Models.Users;

namespace ThemePark.TestModels.Users;

[TestClass]
public class UserWithAllResponseTests
{
    private UserWithAllResponse _response = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _response = new UserWithAllResponse();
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
        Assert.IsNotNull(_response.Roles);
        Assert.AreEqual(0, _response.Roles.Count);
        Assert.AreEqual(string.Empty, _response.FechaRegistro);
    }
}
