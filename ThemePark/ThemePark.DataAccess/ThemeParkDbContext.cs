using Microsoft.EntityFrameworkCore;
using ThemePark.Entities;
using ThemePark.Enums;

namespace ThemePark.DataAccess;

public class ThemeParkDbContext(DbContextOptions<ThemeParkDbContext> options) : DbContext(options)
{
    public DbSet<SystemDateTime> SystemDateTimes { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Visit> Visits { get; set; }
    public DbSet<Session> Sessions { get; set; }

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
                    v => string.Join(",", v.Select(r => r.ToString())),
                    v => v.Split(",", StringSplitOptions.RemoveEmptyEntries)
                        .Select(r => Enum.Parse<Rol>(r)).ToList());
            entity.Property(e => e.FechaRegistro).IsRequired();
        });

        modelBuilder.Entity<Visit>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.AttractionName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.EntryTime).IsRequired();
            entity.Property(e => e.ExitTime).IsRequired(false);
            entity.Property(e => e.IsActive).IsRequired();
        });

        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.Token).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Token).IsUnique();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.ExpirationDate).IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }
}
