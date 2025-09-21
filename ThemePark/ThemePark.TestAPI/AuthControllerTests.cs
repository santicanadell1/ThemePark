using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Users;
using ThemeParkApi.Controllers;

namespace ThemePark.TestAPI;

[TestClass]
public class AuthControllerTests
{
    private Mock<IAuthService> _mockAuthService = null!;
    private AuthController _controller = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockAuthService = new Mock<IAuthService>(MockBehavior.Strict);
        _controller = new AuthController(_mockAuthService.Object);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockAuthService.VerifyAll();
    }

    [TestMethod]
    public void Login_ShouldCallAuthServiceWithCorrectParameters()
    {
        var request = new UserLoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        _mockAuthService.Setup(x => x.Login(request.Email, request.Password))
            .Returns(default((ThemePark.Entities.Session, ThemePark.Entities.User)));

        Assert.ThrowsException<NullReferenceException>(() => _controller.Login(request));
    }

    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void Login_ShouldThrowUnauthorizedAccessException_WhenCredentialsAreInvalid()
    {
        var request = new UserLoginRequest
        {
            Email = "wrong@example.com",
            Password = "wrongpassword"
        };

        _mockAuthService.Setup(x => x.Login(request.Email, request.Password))
            .Throws(new UnauthorizedAccessException("Invalid credentials"));

        _controller.Login(request);
    }
}
