using Microsoft.VisualStudio.TestTools.UnitTesting;
using ThemePark.Entities;

namespace ThemePark.TestDomain;

[TestClass]
public class VisitTests
{
    [TestMethod]
    public void Constructor_ShouldCreateVisit_WhenValidParametersProvided()
    {
        var userId = Guid.NewGuid();
        var attractionName = "Montaña Rusa";
        var entryTime = DateTime.Now;

        var visit = new Visit(userId, attractionName, entryTime);

        Assert.AreEqual(userId, visit.UserId);
        Assert.AreEqual(attractionName, visit.AttractionName);
        Assert.AreEqual(entryTime, visit.EntryTime);
        Assert.IsNull(visit.ExitTime);
        Assert.IsTrue(visit.IsActive);
        Assert.AreNotEqual(Guid.Empty, visit.Id);
    }

    [TestMethod]
    public void Constructor_ShouldThrowArgumentException_WhenUserIdIsEmpty()
    {
        var userId = Guid.Empty;
        var attractionName = "Montaña Rusa";
        var entryTime = DateTime.Now;

        Assert.ThrowsException<ArgumentException>(() => new Visit(userId, attractionName, entryTime));
    }

    [TestMethod]
    public void Constructor_ShouldThrowArgumentException_WhenAttractionNameIsNull()
    {
        var userId = Guid.NewGuid();
        string attractionName = null!;
        var entryTime = DateTime.Now;

        Assert.ThrowsException<ArgumentException>(() => new Visit(userId, attractionName, entryTime));
    }

    [TestMethod]
    public void Constructor_ShouldThrowArgumentException_WhenAttractionNameIsEmpty()
    {
        var userId = Guid.NewGuid();
        var attractionName = string.Empty;
        var entryTime = DateTime.Now;

        Assert.ThrowsException<ArgumentException>(() => new Visit(userId, attractionName, entryTime));
    }

    [TestMethod]
    public void MarkExit_ShouldSetExitTimeAndDeactivateVisit()
    {
        var userId = Guid.NewGuid();
        var attractionName = "Montaña Rusa";
        var entryTime = DateTime.Now;
        var exitTime = DateTime.Now.AddHours(1);

        var visit = new Visit(userId, attractionName, entryTime);
        visit.MarkExit(exitTime);

        Assert.AreEqual(exitTime, visit.ExitTime);
        Assert.IsFalse(visit.IsActive);
    }
}