using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class AuthServiceTests
{
    private Mock<IUserRepository> _mockUserRepository = null!;
    private Mock<ISessionRepository> _mockSessionRepository = null!;
    private IAuthService _authService = null!;
    private User _testUser = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _mockUserRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _mockSessionRepository = new Mock<ISessionRepository>(MockBehavior.Strict);
        _authService = new AuthService(_mockUserRepository.Object, _mockSessionRepository.Object);

        _testUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Nombre = "Test User"
        };
    }

    [TestCleanup]
    public void TestCleanup()
    {
        _mockUserRepository = null!;
        _mockSessionRepository = null!;
        _authService = null!;
        _testUser = null!;
    }

    [TestMethod]
    public void Login_ShouldReturnSession_WhenCredentialsAreValid()
    {
        string email = "test@example.com";
        string password = "password123";

        _mockUserRepository.Setup(r => r.GetByEmailAndPassword(email, password))
                          .Returns(_testUser);
        _mockSessionRepository.Setup(r => r.Add(It.IsAny<Session>()));

        var (session, user) = _authService.Login(email, password);

        Assert.IsNotNull(session);
        Assert.IsNotNull(session.Token);
        Assert.AreNotEqual(string.Empty, session.Token);
        Assert.AreEqual(_testUser.Id, session.UserId);
        Assert.IsNotNull(user);
        Assert.AreEqual(_testUser.Id, user.Id);
    }

    [TestMethod]
    public void ValidateToken_ShouldReturnTrue_WhenTokenIsValid()
    {
        string validToken = "valid-token-123";
        var session = new Session
        {
            Id = Guid.NewGuid(),
            UserId = _testUser.Id,
            Token = validToken,
            ExpirationDate = DateTime.Now.AddHours(1)
        };

        _mockSessionRepository.Setup(r => r.GetByToken(validToken))
                            .Returns(session);

        var result = _authService.ValidateToken(validToken);

        Assert.IsTrue(result);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void Login_ShouldThrowException_WhenCredentialsAreInvalid()
    {
        string email = "invalid@example.com";
        string password = "wrongpassword";

        _mockUserRepository.Setup(r => r.GetByEmailAndPassword(email, password))
                          .Returns((User?)null);

        _authService.Login(email, password);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Login_ShouldThrowException_WhenEmailIsEmpty()
    {
        string emptyEmail = string.Empty;
        string password = "password123";

        _authService.Login(emptyEmail, password);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Login_ShouldThrowException_WhenPasswordIsEmpty()
    {
        string email = "test@example.com";
        string emptyPassword = string.Empty;

        _authService.Login(email, emptyPassword);
    }

    [TestMethod]
    public void ValidateToken_ShouldReturnFalse_WhenTokenIsEmpty()
    {
        string emptyToken = string.Empty;

        var result = _authService.ValidateToken(emptyToken);

        Assert.IsFalse(result);
    }
}
