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

    public (Session Session, User User) Login(string email, string password)
    {
        ValidateLoginParameters(email, password);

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
        return (session, user);
    }

    public bool ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var session = _sessionRepository.GetByToken(token);
        return session != null && session.ExpirationDate > DateTime.Now;
    }

    private void ValidateLoginParameters(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("El email no puede estar vacío o nulo", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("La contraseña no puede estar vacía o nula", nameof(password));
        }
    }

    private string GenerateToken()
    {
        return Guid.NewGuid().ToString();
    }
}