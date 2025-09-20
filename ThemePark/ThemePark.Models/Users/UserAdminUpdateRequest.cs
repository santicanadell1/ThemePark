using ThemePark.Entities;
using ThemePark.Enums;

namespace ThemePark.Models.Users;

public class UserAdminUpdateRequest
{
    public List<Rol> Roles { get; set; } = [];
    public NivelMembresia NivelMembresia { get; set; }

    public User ToEntity(Guid userId)
    {
        return new User
        {
            Id = userId,
            Roles = Roles,
            NivelMembresia = NivelMembresia
        };
    }
}