using ThemePark.Entities;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;

namespace ThemePark.BusinessLogic;

public class UserService(IUserRepository userRepository) : IUserService
{
    private readonly IUserRepository _userRepository = userRepository;

    public User Register(User user)
    {
        if(_userRepository.ExistsByEmail(user.Email))
        {
            throw new ArgumentException($"Ya existe un usuario registrado con el email: {user.Email}", nameof(user.Email));
        }

        if(string.IsNullOrEmpty(user.CodigoIdentificacion))
        {
            user.CodigoIdentificacion = GenerateUniqueCodigoIdentificacion();
        }

        return _userRepository.Add(user);
    }

    public User UpdateProfile(User user)
    {
        _userRepository.GetById(user.Id); // Solo verifica que existe, lanza excepción si no

        // Validar que el email no esté en uso por otro usuario
        if(!string.IsNullOrEmpty(user.Email) && _userRepository.ExistsByEmailExcludingUser(user.Email, user.Id))
        {
            throw new InvalidOperationException($"El email {user.Email} ya está en uso por otro usuario");
        }

        return _userRepository.Update(user);
    }

    public List<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }

    public User GetUserById(Guid id)
    {
        return _userRepository.GetById(id); // Repository ya lanza excepción si no existe
    }

    public User GetUserByCodigoIdentificacion(string codigoIdentificacion)
    {
        return _userRepository.GetByCodigoIdentificacion(codigoIdentificacion);
    }

    public User UpdateUserPrivileges(User user)
    {
        _userRepository.GetById(user.Id); // Solo verifica que existe, lanza excepción si no

        return _userRepository.UpdateAdmin(user);
    }

    public void Delete(Guid id)
    {
        _userRepository.GetById(id); // Solo verifica que existe, lanza excepción si no
        _userRepository.Delete(id);
    }

    private string GenerateUniqueCodigoIdentificacion()
    {
        string codigo;
        do
        {
            codigo = Guid.NewGuid().ToString("N")[..8].ToUpper();
        }
        while(_userRepository.ExistsByCodigoIdentificacion(codigo));

        return codigo;
    }
}
