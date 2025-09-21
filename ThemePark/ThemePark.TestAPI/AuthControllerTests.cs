using Microsoft.AspNetCore.Mvc;
using Moq;
using ThemePark.IBusinessLogic;
using ThemePark.Models.Users;
using ThemeParkApi.Controllers;

namespace ThemePark.TestAPI.Controllers;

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
    public void Login_ShouldReturnOkWithToken_WhenCredentialsAreValid()
    {
        var request = new UserLoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };
        var expectedResponse = new UserLoginResponse
        {
            Token = "valid-api-key",
            User = new UserWithAllResponse()
        };

        _mockAuthService.Setup(x => x.Login(request))
            .Returns(expectedResponse);

        var result = _controller.Login(request);

        Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        var okResult = result as OkObjectResult;
        Assert.IsNotNull(okResult);
        Assert.AreEqual(expectedResponse, okResult.Value);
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

        _mockAuthService.Setup(x => x.Login(request))
            .Throws(new UnauthorizedAccessException("Invalid credentials"));

        _controller.Login(request);
    }
}