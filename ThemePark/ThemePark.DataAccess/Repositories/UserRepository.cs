using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.IDataAccess;

namespace ThemePark.DataAccess.Repositories;

public class UserRepository(ThemeParkDbContext context) : IUserRepository
{
    private readonly ThemeParkDbContext _context = context;

    public User Add(User user)
    {
        // Si es el primer usuario en la base de datos Y viene con roles por defecto (Visitante), asignar rol AdministradorParque
        if(!_context.Users.Any() && (user.Roles == null || !user.Roles.Any() || (user.Roles.Count == 1 && user.Roles.Contains(Rol.Visitante))))
        {
            user.Roles = [Rol.AdministradorParque];
            user.NivelMembresia = NivelMembresia.Premium;
        }

        _context.Users.Add(user);
        _context.SaveChanges();
        return user;
    }

    public bool ExistsByEmail(string email)
    {
        return _context.Users.Any(u => u.Email == email);
    }

    public bool ExistsByEmailExcludingUser(string email, Guid userId)
    {
        return _context.Users.Any(u => u.Email == email && u.Id != userId);
    }

    public bool ExistsByCodigoIdentificacion(string codigoIdentificacion)
    {
        return _context.Users.Any(u => u.CodigoIdentificacion == codigoIdentificacion);
    }

    public bool Exists(Guid id)
    {
        return _context.Users.Any(u => u.Id == id);
    }

    public User GetByEmailAndPassword(string email, string password)
    {
        return _context.Users.FirstOrDefault(u => u.Email == email && u.Contraseña == password);
    }

    public List<User> GetAll()
    {
        return _context.Users.ToList();
    }

    public User? GetById(Guid id)
    {
        var user = _context.Users.FirstOrDefault(u => u.Id == id);
        if(user == null)
        {
            throw new ArgumentException($"Usuario con ID {id} no encontrado", nameof(id));
        }

        return user;
    }

    public User Update(User user)
    {
        var existingUser = GetById(user.Id);

        // Solo actualizar campos que el usuario puede modificar según especificación
        // NO actualizar: Id, NivelMembresia, Roles, FechaRegistro
        existingUser.Nombre = user.Nombre;
        existingUser.Apellido = user.Apellido;
        existingUser.Email = user.Email;
        existingUser.Contraseña = user.Contraseña;
        existingUser.FechaNacimiento = user.FechaNacimiento;

        _context.SaveChanges();
        return existingUser;
    }

    public User UpdateAdmin(User user)
    {
        var existingUser = GetById(user.Id);

        // Admin puede actualizar roles y nivel de membresía
        existingUser.Roles = user.Roles;
        existingUser.NivelMembresia = user.NivelMembresia;

        _context.SaveChanges();
        return existingUser;
    }

    public User GetByCodigoIdentificacion(string codigoIdentificacion)
    {
        var user = _context.Users.FirstOrDefault(u => u.CodigoIdentificacion == codigoIdentificacion);
        if(user == null)
        {
            throw new ArgumentException($"Usuario con código identificación {codigoIdentificacion} no encontrado", nameof(codigoIdentificacion));
        }

        return user;
    }

    public void Delete(Guid id)
    {
        var user = GetById(id);
        _context.Users.Remove(user!);
        _context.SaveChanges();
    }
}
