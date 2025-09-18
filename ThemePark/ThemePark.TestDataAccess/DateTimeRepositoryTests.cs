using Microsoft.EntityFrameworkCore;
using Moq;
using ThemePark.DataAccess;

namespace ThemePark.TestDataAccess;

[TestClass]
public class DateTimeRepositoryTests
{
    private Mock<DbContext> _mockContext = null!;
    private DateTimeRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockContext = new Mock<DbContext>(MockBehavior.Strict);
        _repository = new DateTimeRepository(_mockContext.Object);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _mockContext = null!;
        _repository = null!;
    }

    [TestMethod]
    public void GetCurrentDateTime_ShouldReturnNull_WhenNoCustomDateTimeSet()
    {
        var result = _repository.GetCurrentDateTime();

        Assert.IsNull(result);
    }
}
