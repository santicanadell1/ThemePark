namespace ThemePark.Entities.Roles;

public abstract class Rol
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; } // Foreign Key para la relación con User
    public abstract Enums.Rol TipoRol { get; }
}
