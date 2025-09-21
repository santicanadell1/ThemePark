using ThemePark.Models.Users;

namespace ThemePark.TestModels.Users;

[TestClass]
public class UserLoginRequestTests
{
    private UserLoginRequest _request = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _request = new UserLoginRequest();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _request = null!;
    }

    [TestMethod]
    public void UserLoginRequest_ShouldInitializeWithEmptyEmail()
    {
        Assert.AreEqual(string.Empty, _request.Email);
    }

    [TestMethod]
    public void UserLoginRequest_ShouldInitializeWithEmptyPassword()
    {
        Assert.AreEqual(string.Empty, _request.Password);
    }
}
