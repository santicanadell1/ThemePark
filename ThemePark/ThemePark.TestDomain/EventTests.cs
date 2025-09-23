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

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Event_ShouldThrowArgumentException_WhenIdIsEmpty()
    {
        _event.Id = Guid.Empty;
    }

    [TestMethod]
    public void Event_ShouldSetValidId()
    {
        var validId = Guid.NewGuid();
        _event.Id = validId;
        Assert.AreEqual(validId, _event.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Event_ShouldThrowArgumentException_WhenNameIsEmpty()
    {
        _event.Name = string.Empty;
    }
}