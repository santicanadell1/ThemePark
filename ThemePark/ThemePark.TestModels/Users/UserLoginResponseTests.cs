using ThemePark.Models.Users;

namespace ThemePark.TestModels.Users;

[TestClass]
public class UserLoginResponseTests
{
    private UserLoginResponse _response = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _response = new UserLoginResponse();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _response = null!;
    }

    [TestMethod]
    public void UserLoginResponse_ShouldInitializeWithEmptyToken()
    {
        Assert.AreEqual(string.Empty, _response.Token);
    }

    [TestMethod]
    public void UserLoginResponse_ShouldInitializeWithNullUser()
    {
        Assert.IsNull(_response.User);
    }
}
