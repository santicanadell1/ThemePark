using ThemePark.Entities;
using ThemePark.Enums;
using ThemePark.Models.Enums;

namespace ThemePark.Models.Users;

public class UserAdminUpdateRequest
{
    public List<RolModel> Roles { get; set; } = [];
    public NivelMembresiaModel NivelMembresia { get; set; }

    public User ToEntity(Guid userId)
    {
        return new User
        {
            Id = userId,
            Roles = Roles.Select(r => (Rol)r).ToList(),
            NivelMembresia = (NivelMembresia)NivelMembresia
        };
    }
}
