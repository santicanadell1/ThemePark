using ThemePark.Enums;
using ThemePark.Models.Users;

namespace ThemePark.TestModels.Users;

[TestClass]
public class UserAdminUpdateRequestTests
{
    private UserAdminUpdateRequest _request = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _request = new UserAdminUpdateRequest();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _request = null!;
    }

    [TestMethod]
    public void UserAdminUpdateRequest_ShouldInitializeWithEmptyRoles()
    {
        Assert.IsNotNull(_request.Roles);
        Assert.AreEqual(0, _request.Roles.Count);
    }
}