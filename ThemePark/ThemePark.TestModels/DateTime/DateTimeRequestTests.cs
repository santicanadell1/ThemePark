using ThemePark.Models.DateTime;

namespace ThemePark.TestModels.DateTime;

[TestClass]
public class DateTimeRequestTests
{
    [TestMethod]
    public void DateTimeRequest_ShouldInitializeWithEmptyFechaHora()
    {
        var request = new DateTimeRequest();

        Assert.AreEqual(string.Empty, request.FechaHora);
    }
}
