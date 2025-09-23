using ThemePark.Models.Users;

namespace ThemePark.TestModels.Users;

[TestClass]
public class UserProfileUpdateRequestTests
{
    private UserProfileUpdateRequest _request = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _request = new UserProfileUpdateRequest();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _request = null!;
    }

    [TestMethod]
    public void UserProfileUpdateRequest_ShouldInitializeWithEmptyProperties()
    {
        Assert.AreEqual(string.Empty, _request.Nombre);
        Assert.AreEqual(string.Empty, _request.Apellido);
        Assert.AreEqual(string.Empty, _request.Email);
        Assert.AreEqual(string.Empty, _request.Contraseña);
        Assert.AreEqual(string.Empty, _request.FechaNacimiento);
    }

    [TestMethod]
    public void ToEntity_ShouldReturnUserWithCorrectProperties()
    {
        var userId = Guid.NewGuid();
        _request.Nombre = "Carlos";
        _request.Apellido = "González";
        _request.Email = "carlos.new@email.com";
        _request.Contraseña = "newpassword123";
        _request.FechaNacimiento = "1985-05-20";

        var result = _request.ToEntity(userId);

        Assert.AreEqual(userId, result.Id);
        Assert.AreEqual("Carlos", result.Nombre);
        Assert.AreEqual("González", result.Apellido);
        Assert.AreEqual("carlos.new@email.com", result.Email);
        Assert.AreEqual("newpassword123", result.Contraseña);
        Assert.AreEqual(System.DateTime.Parse("1985-05-20"), result.FechaNacimiento);
    }
}
