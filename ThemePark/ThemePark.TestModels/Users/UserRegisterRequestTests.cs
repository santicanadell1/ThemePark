using ThemePark.Models.Users;

namespace ThemePark.TestModels.Users;

[TestClass]
public class UserRegisterRequestTests
{
    private UserRegisterRequest _request = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _request = new UserRegisterRequest();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _request = null!;
    }

    [TestMethod]
    public void UserRegisterRequest_ShouldInitializeWithEmptyProperties()
    {
        Assert.AreEqual(string.Empty, _request.Nombre);
        Assert.AreEqual(string.Empty, _request.Apellido);
        Assert.AreEqual(string.Empty, _request.Email);
        Assert.AreEqual(string.Empty, _request.Contraseña);
        Assert.AreEqual(string.Empty, _request.FechaNacimiento);
    }
}
