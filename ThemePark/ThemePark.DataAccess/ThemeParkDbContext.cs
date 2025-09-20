using Microsoft.EntityFrameworkCore;
using ThemePark.Domain.Entities;
using ThemePark.Entities;

namespace ThemePark.DataAccess;

public class ThemeParkDbContext(DbContextOptions<ThemeParkDbContext> options) : DbContext(options)
{
    public DbSet<SystemDateTime> SystemDateTimes { get; set; }
    public DbSet<Attraction> Attractions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemDateTime>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CurrentDateTime).IsRequired(false);
        });

        modelBuilder.Entity<Attraction>(entity =>
        {
            entity.HasKey(e => e.Nombre);
            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Tipo).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Descripcion).HasMaxLength(500).IsRequired();
            entity.Property(e => e.EdadMinima).IsRequired();
            entity.Property(e => e.CapacidadMaxima).IsRequired();
            entity.Property(e => e.AforoActual).IsRequired();
            entity.Property(e => e.FechaCreacion).IsRequired();
            entity.Property(e => e.FechaModificacion).IsRequired(false);
            entity.Property(e => e.TieneIncidenciaActiva).IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }
}
