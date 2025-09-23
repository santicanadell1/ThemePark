using ThemePark.Entities;

namespace ThemePark.TestDomain;

[TestClass]
public class EventTests
{
    private Event _event = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _event = new Event();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _event = null!;
    }

    [TestMethod]
    public void Event_ShouldInitializeWithEmptyId()
    {
        Assert.AreEqual(Guid.Empty, _event.Id);
    }
}