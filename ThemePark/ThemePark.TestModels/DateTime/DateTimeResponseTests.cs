using ThemePark.Models.DateTime;

namespace ThemePark.TestModels.DateTime;

[TestClass]
public class DateTimeResponseTests
{
    [TestMethod]
    public void DateTimeResponse_ShouldSetFechaHora_WhenCreatedWithValidDateTime()
    {
        var expectedDateTime = "2025-09-18T15:30";

        var response = new DateTimeResponse(expectedDateTime);

        Assert.AreEqual(expectedDateTime, response.FechaHora);
    }

    [TestMethod]
    public void DateTimeResponse_ShouldAllowFechaHoraModification_WhenPropertyIsSet()
    {
        var initialDateTime = "2025-09-18T15:30";
        var newDateTime = "2025-09-19T16:45";
        var response = new DateTimeResponse(initialDateTime);

        response.FechaHora = newDateTime;

        Assert.AreEqual(newDateTime, response.FechaHora);
    }
}
