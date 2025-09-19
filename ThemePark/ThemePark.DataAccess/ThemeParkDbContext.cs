using Microsoft.EntityFrameworkCore;
using ThemePark.Domain.Entities;

namespace ThemePark.DataAccess;

public class ThemeParkDbContext : DbContext
{
    public ThemeParkDbContext(DbContextOptions<ThemeParkDbContext> options)
        : base(options)
    {
    }

    public DbSet<SystemDateTime> SystemDateTimes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SystemDateTime>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CurrentDateTime).IsRequired(false);
        });

        base.OnModelCreating(modelBuilder);
    }
}
