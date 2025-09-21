using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;

    public AuthService(IUserRepository userRepository, ISessionRepository sessionRepository)
    {
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
    }

    public Session Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("El email no puede estar vacío", nameof(email));
        }

        var user = _userRepository.GetByEmailAndPassword(email, password);
        if (user == null)
        {
            throw new InvalidOperationException("Credenciales inválidas");
        }

        var session = new Session
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = GenerateToken(),
            CreatedAt = DateTime.Now,
            ExpirationDate = DateTime.Now.AddDays(1)
        };

        _sessionRepository.Add(session);
        return session;
    }

    public bool ValidateToken(string token)
    {
        var session = _sessionRepository.GetByToken(token);
        return session != null && session.ExpirationDate > DateTime.Now;
    }

    private string GenerateToken()
    {
        return Guid.NewGuid().ToString();
    }
}