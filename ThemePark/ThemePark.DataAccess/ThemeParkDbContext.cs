using Microsoft.EntityFrameworkCore;
using ThemePark.Entities;
using ThemePark.Enums;

namespace ThemePark.DataAccess;

public class ThemeParkDbContext(DbContextOptions<ThemeParkDbContext> options) : DbContext(options)
{
    public DbSet<SystemDateTime> SystemDateTimes { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemDateTime>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CurrentDateTime).IsRequired(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Contraseña).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FechaNacimiento).IsRequired();
            entity.Property(e => e.NivelMembresia).IsRequired();
            entity.Property(e => e.Roles)
                .HasConversion(
                    v => string.Join(',', v.Select(r => (int)r)),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(r => (Rol)int.Parse(r)).ToList())
                .HasColumnName("Roles");
            entity.Property(e => e.FechaRegistro).IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }
}
