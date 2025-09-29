using Microsoft.EntityFrameworkCore;
using ThemePark.Entities;
using ThemePark.Entities.Roles;
using ThemePark.Entities.Tickets;

namespace ThemePark.DataAccess;

public class ThemeParkDbContext(DbContextOptions<ThemeParkDbContext> options) : DbContext(options)
{
    public DbSet<SystemDateTime> SystemDateTimes { get; set; }
    public DbSet<Attraction> Attractions { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Visit> Visits { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<ScoringStrategy> ScoringStrategies { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<UserRanking> UserRankings { get; set; }
    public DbSet<Entities.Roles.Rol> Roles { get; set; }
    public DbSet<Incident> Incidents { get; set; }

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

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Contraseña).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FechaNacimiento).IsRequired();
            entity.HasMany(e => e.Roles)
                .WithOne()
                .HasForeignKey(r => r.UserId);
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

        modelBuilder.Entity<ScoringStrategy>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Type).IsRequired()
                .HasConversion<string>();
            entity.Property(e => e.Description).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Configuration).IsRequired().HasColumnType("TEXT");
            entity.Property(e => e.Active).IsRequired();
            entity.Property(e => e.CreatedDate).IsRequired();
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Fecha).IsRequired();
            entity.Property(e => e.Hora).IsRequired();
            entity.Property(e => e.Aforo).IsRequired();
            entity.Property(e => e.CostoAdicional).IsRequired().HasColumnType("decimal(18,2)");
            entity.HasMany(e => e.Atracciones)
                .WithMany()
                .UsingEntity(j => j.ToTable("EventAttractions"));
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CodigoQR).IsRequired();
            entity.HasIndex(e => e.CodigoQR).IsUnique();
            entity.Property(e => e.FechaVisita).IsRequired();
            entity.Property(e => e.CodigoIdentificacionUsuario).IsRequired().HasMaxLength(50);
            entity.Property(e => e.FechaCompra).IsRequired();

            entity.HasDiscriminator<string>("TipoTicket")
                .HasValue<GeneralTicket>("General")
                .HasValue<EventTicket>("Evento");
        });

        modelBuilder.Entity<EventTicket>(entity =>
        {
            entity.Property(e => e.EventoId).IsRequired();
        });

        modelBuilder.Entity<UserRanking>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Posicion).IsRequired();
            entity.Property(e => e.Puntos).IsRequired();
            entity.Property(e => e.Fecha).IsRequired();
            entity.HasOne(e => e.Usuario).WithMany().HasForeignKey("UserId");
        });

        // Configuración TPH para Roles - versión simplificada
        modelBuilder.Entity<Entities.Roles.Rol>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<Entities.Roles.Rol>()
            .Property(e => e.UserId)
            .IsRequired();

        modelBuilder.Entity<Entities.Roles.Rol>()
            .ToTable("Roles")
            .HasDiscriminator<string>("TipoRol");

        modelBuilder.Entity<RolVisitante>()
            .HasBaseType<Entities.Roles.Rol>();

        modelBuilder.Entity<RolAdministradorParque>()
            .HasBaseType<Entities.Roles.Rol>();

        modelBuilder.Entity<RolOperadorAtraccion>()
            .HasBaseType<Entities.Roles.Rol>();

        modelBuilder.Entity<RolVisitante>()
            .Property(e => e.NivelMembresia)
            .IsRequired()
            .HasConversion<string>();

        base.OnModelCreating(modelBuilder);
    }
}
