using ThemePark.Domain;

namespace ThemePark.TestDomain;

[TestClass]
public class UserTests
{
    private User _user = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _user = new User();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _user = null!;
    }

    [TestMethod]
    public void User_ShouldInitializeWithEmptyId()
    {
        Assert.AreEqual(Guid.Empty, _user.Id);
    }

    [TestMethod]
    public void User_ShouldInitializeWithEmptyNombre()
    {
        Assert.AreEqual(string.Empty, _user.Nombre);
    }
}