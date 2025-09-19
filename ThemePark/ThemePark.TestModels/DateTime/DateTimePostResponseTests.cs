using ThemePark.Models.DateTime;

namespace ThemePark.TestModels.DateTime;

[TestClass]
public class DateTimePostResponseTests
{
    [TestMethod]
    public void DateTimePostResponse_ShouldSetProperties_WhenCreatedWithValidParameters()
    {
        var expectedDateTime = "2025-09-18T15:30";
        var expectedMessage = "Fecha y hora actualizada correctamente";

        var response = new DateTimePostResponse(expectedDateTime, expectedMessage);

        Assert.AreEqual(expectedDateTime, response.FechaHora);
        Assert.AreEqual(expectedMessage, response.Mensaje);
    }

    [TestMethod]
    public void DateTimePostResponse_ShouldAllowPropertyModification_WhenPropertiesAreSet()
    {
        var initialDateTime = "2025-09-18T15:30";
        var initialMessage = "Initial message";
        var newDateTime = "2025-09-19T16:45";
        var newMessage = "Updated message";
        var response = new DateTimePostResponse(initialDateTime, initialMessage);

        response.FechaHora = newDateTime;
        response.Mensaje = newMessage;

        Assert.AreEqual(newDateTime, response.FechaHora);
        Assert.AreEqual(newMessage, response.Mensaje);
    }
}
