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
        Assert.AreEqual(string.Empty, _request.FechaNacimiento);
    }
}
